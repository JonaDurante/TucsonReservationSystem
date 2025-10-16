namespace TucsonReservationSystem.Application.DTOs;

public class ReservationResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int? TableNumber { get; set; }
}
