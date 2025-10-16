using TucsonReservationSystem.Application.DTOs;
using TucsonReservationSystem.Application.Services;
using TucsonReservationSystem.Domain.Entities;
using TucsonReservationSystem.Domain.Enums;
using TucsonReservationSystem.Infrastructure.Repositories;

namespace TucsonReservationSystem.Tests;

public class ReservationServiceTests
{
    private readonly ReservationService _reservationService;
    private readonly InMemoryCustomerRepository _customerRepository;
    private readonly InMemoryTableRepository _tableRepository;
    private readonly InMemoryReservationRepository _reservationRepository;
    private readonly InMemoryWaitingCustomerRepository _waitingCustomerRepository;

    public ReservationServiceTests()
    {
        _customerRepository = new InMemoryCustomerRepository();
        _tableRepository = new InMemoryTableRepository();
        _reservationRepository = new InMemoryReservationRepository();
        _waitingCustomerRepository = new InMemoryWaitingCustomerRepository();

        _reservationService = new ReservationService(
            _reservationRepository,
            _customerRepository,
            _tableRepository,
            _waitingCustomerRepository
        );
    }

    [Fact]
    public async Task CreateReservation_ValidClassicCustomer_ShouldSucceed()
    {
        var futureDate = DateTime.Now.AddDays(3);
        var newReservation = new NewReservationDto
        {
            NumberClient = 1,
            ReservationDate = futureDate
        };

        var result = await _reservationService.CreateReservationAsync(newReservation);

        Assert.True(result.Success);
        Assert.Contains("successfully", result.Message);
        Assert.NotNull(result.TableNumber);
        Assert.True(result.TableNumber >= 1 && result.TableNumber <= 18);
    }

    [Fact]
    public async Task CreateReservation_ValidCustomer_ShouldSucceedWithProperAdvanceTime()
    {
        var futureDate = DateTime.Now.AddDays(3); 
        var newReservation = new NewReservationDto
        {
            NumberClient = 1, 
            ReservationDate = futureDate
        };

        var result = await _reservationService.CreateReservationAsync(newReservation);

        Assert.True(result.Success);
        Assert.Contains("successfully", result.Message);
    }

    [Fact]
    public async Task CreateReservation_DiamondCustomer_ShouldAlwaysSucceed()
    {
        var futureDate = DateTime.Now.AddHours(1);
        var newReservation = new NewReservationDto
        {
            NumberClient = 4,
            ReservationDate = futureDate
        };

        var result = await _reservationService.CreateReservationAsync(newReservation);

        Assert.True(result.Success);
        Assert.NotNull(result.TableNumber);
        Assert.True(result.TableNumber >= 34 && result.TableNumber <= 40);
    }

    [Fact]
    public async Task CreateReservation_AllowsMultipleReservationsPerCustomer()
    {
        var futureDate = DateTime.Now.AddDays(3);
        var newReservation = new NewReservationDto
        {
            NumberClient = 1,
            ReservationDate = futureDate
        };

        var result1 = await _reservationService.CreateReservationAsync(newReservation);
        Assert.True(result1.Success);
        Assert.NotNull(result1.TableNumber);
        
        var result2 = await _reservationService.CreateReservationAsync(newReservation);
        Assert.True(result2.Success);
        Assert.NotNull(result2.TableNumber);
    }

    [Fact]
    public async Task CreateReservation_NonExistentCustomer_ShouldFail()
    {
        var futureDate = DateTime.Now.AddDays(3);
        var newReservation = new NewReservationDto
        {
            NumberClient = 999,
            ReservationDate = futureDate
        };

        var result = await _reservationService.CreateReservationAsync(newReservation);

        Assert.False(result.Success);
        Assert.Contains("not found", result.Message);
    }

    [Fact]
    public async Task CreateReservation_ValidGoldCustomer_ShouldSucceed()
    {
        var futureDate = DateTime.Now.AddDays(4);
        var newReservation = new NewReservationDto
        {
            NumberClient = 2,
            ReservationDate = futureDate
        };

        var result = await _reservationService.CreateReservationAsync(newReservation);

        Assert.True(result.Success);
        Assert.Contains("successfully", result.Message);
        Assert.NotNull(result.TableNumber);
        Assert.True(result.TableNumber >= 19 && result.TableNumber <= 33);
    }

    [Fact]
    public async Task GetAllReservations_ShouldReturnAllReservations()
    {
        var futureDate = DateTime.Now.AddDays(3);
        var reservation1 = new NewReservationDto { NumberClient = 1, ReservationDate = futureDate };
        var reservation2 = new NewReservationDto { NumberClient = 2, ReservationDate = futureDate.AddDays(1) };

        await _reservationService.CreateReservationAsync(reservation1);
        await _reservationService.CreateReservationAsync(reservation2);

        var result = await _reservationService.GetAllReservationsAsync();

        Assert.Equal(2, result.Count());
        Assert.Contains(result, r => r.NumberClient == 1);
        Assert.Contains(result, r => r.NumberClient == 2);
    }

    [Fact]
    public async Task CreateReservation_WhenNoTablesAvailable_ShouldAddToWaitingList()
    {
        var futureDate = DateTime.Now.AddDays(3);
        for (int tableNum = 1; tableNum <= 40; tableNum++)
        {
            _reservationRepository.Add(new Reservation 
            { 
                CustomerNumber = 1, 
                ReservationDate = futureDate, 
                TableNumber = tableNum 
            });
        }
        
        var newReservation = new NewReservationDto { NumberClient = 1, ReservationDate = futureDate };
        var result = await _reservationService.CreateReservationAsync(newReservation);
        
        Assert.False(result.Success);
        Assert.Contains("waiting list", result.Message);
        
        var waitingList = await _reservationService.GetWaitingListAsync();
        Assert.NotEmpty(waitingList);
    }

    [Fact]
    public void TableRepository_ShouldHaveCorrectTableDistribution()
    {
        var allTables = _tableRepository.GetAll().ToList();

        Assert.Equal(40, allTables.Count);
        Assert.Equal(18, allTables.Count(t => t.Covers == 2));
        Assert.Equal(15, allTables.Count(t => t.Covers == 4));
        Assert.Equal(7, allTables.Count(t => t.Covers == 6));
        
        Assert.True(allTables.Where(t => t.Covers == 2).All(t => t.Number >= 1 && t.Number <= 18));
        Assert.True(allTables.Where(t => t.Covers == 4).All(t => t.Number >= 19 && t.Number <= 33));
        Assert.True(allTables.Where(t => t.Covers == 6).All(t => t.Number >= 34 && t.Number <= 40));
    }

    [Fact]
    public void CustomerRepository_ShouldHaveCorrectCustomerCategories()
    {
        var allCustomers = _customerRepository.GetAll().ToList();

        Assert.Equal(10, allCustomers.Count);
        Assert.Contains(allCustomers, c => c.Category == CustomerCategory.Classic);
        Assert.Contains(allCustomers, c => c.Category == CustomerCategory.Gold);
        Assert.Contains(allCustomers, c => c.Category == CustomerCategory.Platinum);
        Assert.Contains(allCustomers, c => c.Category == CustomerCategory.Diamond);
        
        var john = allCustomers.FirstOrDefault(c => c.Number == 1);
        Assert.NotNull(john);
        Assert.Equal(CustomerCategory.Classic, john.Category);
        Assert.Equal(2, john.UsualCovers);
    }

    [Fact]
    public async Task CreateReservation_ClassicCustomerTooEarly_ShouldFail()
    {
        var tooEarlyDate = DateTime.Now.AddHours(24); 
        var newReservation = new NewReservationDto
        {
            NumberClient = 1, 
            ReservationDate = tooEarlyDate
        };

        var result = await _reservationService.CreateReservationAsync(newReservation);

        Assert.False(result.Success);
        Assert.Contains("requires at least 48 hours", result.Message);
    }

    [Fact]
    public async Task CreateReservation_GoldCustomerTooEarly_ShouldFail()
    {
        var tooEarlyDate = DateTime.Now.AddHours(48); 
        var newReservation = new NewReservationDto
        {
            NumberClient = 2, 
            ReservationDate = tooEarlyDate
        };

        var result = await _reservationService.CreateReservationAsync(newReservation);

        Assert.False(result.Success);
        Assert.Contains("requires at least 72 hours", result.Message);
    }

    [Fact]
    public async Task CreateReservation_DiamondCustomerNoRestriction_ShouldSucceed()
    {
        var immediateDate = DateTime.Now.AddMinutes(30);
        var newReservation = new NewReservationDto
        {
            NumberClient = 4,
            ReservationDate = immediateDate
        };

        var result = await _reservationService.CreateReservationAsync(newReservation);

        Assert.True(result.Success);
        Assert.NotNull(result.TableNumber);
    }

    [Fact]
    public async Task DeleteReservation_ExistingReservation_ShouldSucceed()
    {
        var futureDate = DateTime.Now.AddDays(3);
        var newReservation = new NewReservationDto
        {
            NumberClient = 1,
            ReservationDate = futureDate
        };

        var createResult = await _reservationService.CreateReservationAsync(newReservation);
        Assert.True(createResult.Success);

        var deleteResult = await _reservationService.DeleteReservationAsync(1, futureDate);

        Assert.True(deleteResult.Success);
        Assert.Contains("deleted successfully", deleteResult.Message);
    }

    [Fact]
    public async Task DeleteReservation_NonExistentReservation_ShouldFail()
    {
        var futureDate = DateTime.Now.AddDays(3);
        
        var result = await _reservationService.DeleteReservationAsync(999, futureDate);

        Assert.False(result.Success);
        Assert.Contains("not found", result.Message);
    }

    public async Task DeleteReservation_ShouldReasignFromWaitingList()
    {
        var futureDate = DateTime.Now.AddDays(3);
        
        for (int tableNum = 1; tableNum <= 40; tableNum++)
        {
            _reservationRepository.Add(new Reservation 
            { 
                CustomerNumber = 1, 
                ReservationDate = futureDate, 
                TableNumber = tableNum 
            });
        }
        
        var waitingReservation = new NewReservationDto 
        { 
            NumberClient = 4, 
            ReservationDate = futureDate 
        };
        
        var waitingResult = await _reservationService.CreateReservationAsync(waitingReservation);
        Assert.False(waitingResult.Success);
        Assert.Contains("waiting list", waitingResult.Message);
        
        var waitingList = await _reservationService.GetWaitingListAsync();
        Assert.NotEmpty(waitingList);
        
        var deleteResult = await _reservationService.DeleteReservationAsync(1, futureDate);
        Assert.True(deleteResult.Success);
    
        var updatedWaitingList = await _reservationService.GetWaitingListAsync();
        var updatedReservations = await _reservationService.GetAllReservationsAsync();
        
        Assert.True(updatedWaitingList.Count() < waitingList.Count() || 
                   updatedReservations.Any(r => r.NumberClient == 4));
    }
}
