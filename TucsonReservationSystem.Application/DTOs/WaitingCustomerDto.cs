namespace TucsonReservationSystem.Application.DTOs;

public class WaitingCustomerDto
{
    public int NumberClient { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerCategory { get; set; } = string.Empty;
    public DateTime ReservationDate { get; set; }
    public DateTime RequestDate { get; set; }
    public int RequiredCovers { get; set; }
}
