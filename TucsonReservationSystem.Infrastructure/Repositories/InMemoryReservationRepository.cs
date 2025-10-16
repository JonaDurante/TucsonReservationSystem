using TucsonReservationSystem.Domain.Entities;
using TucsonReservationSystem.Domain.Repositories;

namespace TucsonReservationSystem.Infrastructure.Repositories;

public class InMemoryReservationRepository : IReservationRepository
{
    private readonly List<Reservation> _reservations = new();

    public IEnumerable<Reservation> GetAll()
    {
        return _reservations.ToList();
    }

    public void Add(Reservation reservation)
    {
        _reservations.Add(reservation);
    }

    public bool Remove(int customerNumber, DateTime reservationDate)
    {
        var reservation = _reservations.FirstOrDefault(r => 
            r.CustomerNumber == customerNumber && 
            r.ReservationDate.Date == reservationDate.Date);
        
        if (reservation != null)
        {
            _reservations.Remove(reservation);
            return true;
        }
        return false;
    }

    public IEnumerable<Reservation> GetByDate(DateTime date)
    {
        return _reservations.Where(r => r.ReservationDate.Date == date.Date).ToList();
    }
}