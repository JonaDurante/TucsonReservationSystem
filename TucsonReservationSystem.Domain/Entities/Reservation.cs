namespace TucsonReservationSystem.Domain.Entities;

public class Reservation
{
    public int CustomerNumber { get; set; }
    public DateTime ReservationDate { get; set; }
    public int TableNumber { get; set; }
}
