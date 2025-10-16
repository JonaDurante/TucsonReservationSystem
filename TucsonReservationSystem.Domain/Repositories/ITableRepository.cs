using TucsonReservationSystem.Domain.Entities;

namespace TucsonReservationSystem.Domain.Repositories;

public interface ITableRepository
{
    IEnumerable<Table> GetAll();
    Table? GetByNumber(int number);
    Table? FindSmallestAvailableTable(int requiredCovers, DateTime date);
}
