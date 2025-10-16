using TucsonReservationSystem.Application.DTOs;

namespace TucsonReservationSystem.Application.Services;

public interface IReservationService
{
    Task<ReservationResultDto> CreateReservationAsync(NewReservationDto newReservation);
    Task<IEnumerable<ReservationDto>> GetAllReservationsAsync();
    Task<IEnumerable<WaitingCustomerDto>> GetWaitingListAsync();
    Task<ReservationResultDto> DeleteReservationAsync(int customerNumber, DateTime reservationDate);
}
