using TucsonReservationSystem.Domain.Entities;

namespace TucsonReservationSystem.Domain.Repositories;

public interface IReservationRepository
{
    IEnumerable<Reservation> GetAll();
    void Add(Reservation reservation);
    bool Remove(int customerNumber, DateTime reservationDate);
    IEnumerable<Reservation> GetByDate(DateTime date);
}
