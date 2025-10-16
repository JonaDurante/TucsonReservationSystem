namespace TucsonReservationSystem.Domain.Entities;

public class WaitingCustomer
{
    public int CustomerNumber { get; set; }
    public DateTime ReservationDate { get; set; }
    public DateTime RequestDate { get; set; }
    public int RequiredCovers { get; set; }
}
