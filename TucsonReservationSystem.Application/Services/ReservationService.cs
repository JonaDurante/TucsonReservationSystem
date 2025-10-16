using TucsonReservationSystem.Application.DTOs;
using TucsonReservationSystem.Domain.Entities;
using TucsonReservationSystem.Domain.Enums;
using TucsonReservationSystem.Domain.Repositories;

namespace TucsonReservationSystem.Application.Services;

public class ReservationService : IReservationService
{
    private readonly IReservationRepository _reservationRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly ITableRepository _tableRepository;
    private readonly IWaitingCustomerRepository _waitingCustomerRepository;

    public ReservationService(
        IReservationRepository reservationRepository,
        ICustomerRepository customerRepository,
        ITableRepository tableRepository,
        IWaitingCustomerRepository waitingCustomerRepository)
    {
        _reservationRepository = reservationRepository;
        _customerRepository = customerRepository;
        _tableRepository = tableRepository;
        _waitingCustomerRepository = waitingCustomerRepository;
    }

    public async Task<ReservationResultDto> CreateReservationAsync(NewReservationDto newReservation)
    {
        var customer = _customerRepository.GetByNumber(newReservation.NumberClient);
        if (customer == null)
        {
            return new ReservationResultDto
            {
                Success = false,
                Message = "Customer not found"
            };
        }

        if (!CanCustomerReserveAtThisTime(customer, newReservation.ReservationDate))
        {
            var requiredHours = GetRequiredAdvanceHours(customer.Category);
            return new ReservationResultDto
            {
                Success = false,
                Message = $"Customer category {customer.Category} requires at least {requiredHours} hours in advance"
            };
        }

        var availableTable = FindAvailableTable(customer.UsualCovers, newReservation.ReservationDate);
        
        if (availableTable == null)
        {
            var waitingCustomer = new WaitingCustomer
            {
                CustomerNumber = newReservation.NumberClient,
                ReservationDate = newReservation.ReservationDate,
                RequestDate = DateTime.Now,
                RequiredCovers = customer.UsualCovers
            };
            
            _waitingCustomerRepository.Add(waitingCustomer);
            
            return new ReservationResultDto
            {
                Success = false,
                Message = "No tables available. Customer added to waiting list."
            };
        }

        var reservation = new Reservation
        {
            CustomerNumber = newReservation.NumberClient,
            ReservationDate = newReservation.ReservationDate,
            TableNumber = availableTable.Number
        };

        _reservationRepository.Add(reservation);

        return new ReservationResultDto
        {
            Success = true,
            Message = "Reservation created successfully",
            TableNumber = availableTable.Number
        };
    }

    public async Task<IEnumerable<ReservationDto>> GetAllReservationsAsync()
    {
        var reservations = _reservationRepository.GetAll();
        var result = new List<ReservationDto>();

        foreach (var reservation in reservations)
        {
            result.Add(new ReservationDto
            {
                NumberClient = reservation.CustomerNumber,
                ReservationDate = reservation.ReservationDate
            });
        }

        return result;
    }

    public async Task<IEnumerable<WaitingCustomerDto>> GetWaitingListAsync()
    {
        var waitingCustomers = _waitingCustomerRepository.GetAll();
        var result = new List<WaitingCustomerDto>();

        foreach (var waitingCustomer in waitingCustomers)
        {
            var customer = _customerRepository.GetByNumber(waitingCustomer.CustomerNumber);
            if (customer != null)
            {
                result.Add(new WaitingCustomerDto
                {
                    NumberClient = waitingCustomer.CustomerNumber,
                    CustomerName = customer.Name,
                    CustomerCategory = customer.Category.ToString(),
                    ReservationDate = waitingCustomer.ReservationDate,
                    RequestDate = waitingCustomer.RequestDate,
                    RequiredCovers = waitingCustomer.RequiredCovers
                });
            }
        }

        return result.OrderBy(w => w.RequestDate).ThenByDescending(w => GetCategoryPriority(w.CustomerCategory));
    }

    public async Task<ReservationResultDto> DeleteReservationAsync(int customerNumber, DateTime reservationDate)
    {
        var removed = _reservationRepository.Remove(customerNumber, reservationDate);
        
        if (!removed)
        {
            return new ReservationResultDto
            {
                Success = false,
                Message = "Reservation not found"
            };
        }

        await ProcessWaitingListForDate(reservationDate);

        return new ReservationResultDto
        {
            Success = true,
            Message = "Reservation deleted successfully"
        };
    }

    private async Task ProcessWaitingListForDate(DateTime date)
    {
        var waitingCustomers = _waitingCustomerRepository.GetAll()
            .Where(w => w.ReservationDate.Date == date.Date)
            .OrderBy(w => w.RequestDate)
            .ThenByDescending(w => GetCustomerCategoryPriority(w.CustomerNumber));

        foreach (var waitingCustomer in waitingCustomers)
        {
            var customer = _customerRepository.GetByNumber(waitingCustomer.CustomerNumber);
            if (customer == null) continue;

            var availableTable = FindAvailableTable(customer.UsualCovers, date);
            if (availableTable != null)
            {
                var reservation = new Reservation
                {
                    CustomerNumber = waitingCustomer.CustomerNumber,
                    ReservationDate = date,
                    TableNumber = availableTable.Number
                };
                
                _reservationRepository.Add(reservation);
                _waitingCustomerRepository.Remove(waitingCustomer.CustomerNumber, date);
                
                break; 
            }
        }
    }

    private int GetCustomerCategoryPriority(int customerNumber)
    {
        var customer = _customerRepository.GetByNumber(customerNumber);
        return customer?.Category switch
        {
            CustomerCategory.Diamond => 4,
            CustomerCategory.Platinum => 3,
            CustomerCategory.Gold => 2,
            CustomerCategory.Classic => 1,
            _ => 0
        };
    }

    private int GetCategoryPriority(string category)
    {
        return category switch
        {
            "Diamond" => 4,
            "Platinum" => 3,
            "Gold" => 2,
            "Classic" => 1,
            _ => 0
        };
    }

    private bool CanCustomerReserveAtThisTime(Customer customer, DateTime reservationDate)
    {
        var hoursInAdvance = (reservationDate - DateTime.Now).TotalHours;
        var requiredHours = GetRequiredAdvanceHours(customer.Category);
        
        return hoursInAdvance >= requiredHours;
    }

    private int GetRequiredAdvanceHours(CustomerCategory category)
    {
        return category switch
        {
            CustomerCategory.Classic => 48,
            CustomerCategory.Gold => 72,
            CustomerCategory.Platinum => 96,
            CustomerCategory.Diamond => 0,
            _ => 48 
        };
    }

    private Table? FindAvailableTable(int requiredCovers, DateTime date)
    {
        var allTables = _tableRepository.GetAll()
            .Where(t => t.Covers >= requiredCovers)
            .OrderBy(t => t.Covers)
            .ThenBy(t => t.Number);

        var reservedTableNumbers = _reservationRepository.GetByDate(date)
            .Select(r => r.TableNumber)
            .ToHashSet();

        return allTables.FirstOrDefault(t => !reservedTableNumbers.Contains(t.Number));
    }

}