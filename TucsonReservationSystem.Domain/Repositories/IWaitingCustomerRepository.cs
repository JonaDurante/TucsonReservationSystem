using TucsonReservationSystem.Domain.Entities;

namespace TucsonReservationSystem.Domain.Repositories;

public interface IWaitingCustomerRepository
{
    IEnumerable<WaitingCustomer> GetAll();
    void Add(WaitingCustomer waitingCustomer);
    bool Remove(WaitingCustomer waitingCustomer);
    bool Remove(int customerNumber, DateTime date);
    IEnumerable<WaitingCustomer> GetByDate(DateTime date);
}
