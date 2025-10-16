using TucsonReservationSystem.Domain.Entities;
using TucsonReservationSystem.Domain.Repositories;

namespace TucsonReservationSystem.Infrastructure.Repositories;

public class InMemoryTableRepository : ITableRepository
{
    private readonly List<Table> _tables = new();

    public InMemoryTableRepository()
    {
        var tables = new List<Table>();
        
        for (int i = 1; i <= 18; i++)
        {
            tables.Add(new Table { Number = i, Covers = 2 });
        }
        
        for (int i = 19; i <= 33; i++)
        {
            tables.Add(new Table { Number = i, Covers = 4 });
        }
        
        for (int i = 34; i <= 40; i++)
        {
            tables.Add(new Table { Number = i, Covers = 6 });
        }
        
        _tables.AddRange(tables);
    }

    public IEnumerable<Table> GetAll()
    {
        return _tables;
    }

    public Table? GetByNumber(int number)
    {
        return _tables.FirstOrDefault(t => t.Number == number);
    }

    public Table? FindSmallestAvailableTable(int requiredCovers, DateTime date)
    {
        return _tables
            .Where(t => t.Covers >= requiredCovers)
            .OrderBy(t => t.Covers)
            .ThenBy(t => t.Number)
            .FirstOrDefault();
    }
}