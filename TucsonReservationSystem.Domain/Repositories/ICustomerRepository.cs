using TucsonReservationSystem.Domain.Entities;

namespace TucsonReservationSystem.Domain.Repositories;

public interface ICustomerRepository
{
    Customer? GetByNumber(int number);
    IEnumerable<Customer> GetAll();
}
