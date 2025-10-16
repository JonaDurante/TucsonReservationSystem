using TucsonReservationSystem.Domain.Enums;

namespace TucsonReservationSystem.Domain.Entities;

public class Customer
{
    public int Number { get; set; }
    public string Name { get; set; } = string.Empty;
    public CustomerCategory Category { get; set; }
    public int UsualCovers { get; set; }
}
