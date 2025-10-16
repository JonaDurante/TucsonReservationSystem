using TucsonReservationSystem.Domain.Entities;
using TucsonReservationSystem.Domain.Repositories;

namespace TucsonReservationSystem.Infrastructure.Repositories;

public class InMemoryWaitingCustomerRepository : IWaitingCustomerRepository
{
    private readonly List<WaitingCustomer> _waitingCustomers = new();

    public IEnumerable<WaitingCustomer> GetAll()
    {
        return _waitingCustomers
            .OrderBy(w => w.RequestDate)
            .ToList();
    }

    public void Add(WaitingCustomer waitingCustomer)
    {
        _waitingCustomers.Add(waitingCustomer);
    }

    public bool Remove(WaitingCustomer waitingCustomer)
    {
        return _waitingCustomers.Remove(waitingCustomer);
    }

    public bool Remove(int customerNumber, DateTime date)
    {
        var waitingCustomer = _waitingCustomers.FirstOrDefault(w => 
            w.CustomerNumber == customerNumber && 
            w.ReservationDate.Date == date.Date);
        
        if (waitingCustomer != null)
        {
            _waitingCustomers.Remove(waitingCustomer);
            return true;
        }
        return false;
    }

    public IEnumerable<WaitingCustomer> GetByDate(DateTime date)
    {
        return _waitingCustomers
            .Where(w => w.ReservationDate.Date == date.Date)
            .OrderBy(w => w.RequestDate)
            .ToList();
    }
}