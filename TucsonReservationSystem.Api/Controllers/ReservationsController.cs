using Microsoft.AspNetCore.Mvc;
using TucsonReservationSystem.Application.DTOs;
using TucsonReservationSystem.Application.Services;

namespace TucsonReservationSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    private readonly IReservationService _reservationService;

    public ReservationsController(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    [HttpPost]
    public async Task<ActionResult<ReservationResultDto>> CreateReservation([FromBody] NewReservationDto newReservation)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _reservationService.CreateReservationAsync(newReservation);
            
            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Internal server error", details = ex.Message });
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReservationDto>>> GetAllReservations()
    {
        try
        {
            var reservations = await _reservationService.GetAllReservationsAsync();
            return Ok(reservations);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Internal server error", details = ex.Message });
        }
    }


    [HttpGet("waiting-list")]
    public async Task<ActionResult<IEnumerable<WaitingCustomerDto>>> GetWaitingList()
    {
        try
        {
            var waitingList = await _reservationService.GetWaitingListAsync();
            return Ok(waitingList);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Internal server error", details = ex.Message });
        }
    }

    [HttpDelete("{customerNumber}/{reservationDate}")]
    public async Task<ActionResult<ReservationResultDto>> DeleteReservation(int customerNumber, DateTime reservationDate)
    {
        try
        {
            var result = await _reservationService.DeleteReservationAsync(customerNumber, reservationDate);
            
            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return NotFound(result);
            }
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Internal server error", details = ex.Message });
        }
    }

}
