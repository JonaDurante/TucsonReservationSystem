using TucsonReservationSystem.Domain.Entities;
using TucsonReservationSystem.Domain.Enums;
using TucsonReservationSystem.Domain.Repositories;

namespace TucsonReservationSystem.Infrastructure.Repositories;

public class InMemoryCustomerRepository : ICustomerRepository
{
    private readonly List<Customer> _customers = new();

    public InMemoryCustomerRepository()
    {
        _customers.AddRange(new[]
        {
            new Customer { Number = 1, Name = "John Perez", Category = CustomerCategory.Classic, UsualCovers = 2 },
            new Customer { Number = 2, Name = "Mary Garcia", Category = CustomerCategory.Gold, UsualCovers = 4 },
            new Customer { Number = 3, Name = "Charles Lopez", Category = CustomerCategory.Platinum, UsualCovers = 2 },
            new Customer { Number = 4, Name = "Anna Martinez", Category = CustomerCategory.Diamond, UsualCovers = 6 },
            new Customer { Number = 5, Name = "Louis Rodriguez", Category = CustomerCategory.Classic, UsualCovers = 4 },
            new Customer { Number = 6, Name = "Sophie Gonzalez", Category = CustomerCategory.Gold, UsualCovers = 2 },
            new Customer { Number = 7, Name = "James Fernandez", Category = CustomerCategory.Platinum, UsualCovers = 6 },
            new Customer { Number = 8, Name = "Laura Sanchez", Category = CustomerCategory.Diamond, UsualCovers = 4 },
            new Customer { Number = 9, Name = "Robert Silva", Category = CustomerCategory.Classic, UsualCovers = 2 },
            new Customer { Number = 10, Name = "Carmen Torres", Category = CustomerCategory.Gold, UsualCovers = 6 }
        });
    }

    public Customer? GetByNumber(int number)
    {
        return _customers.FirstOrDefault(c => c.Number == number);
    }

    public IEnumerable<Customer> GetAll()
    {
        return _customers;
    }
}