using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReservationSystem.Core.DTOs;
using ReservationSystem.Core.Interfaces;
using System.Security.Claims;

namespace ReservationSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReservationController : ControllerBase
    {
        private readonly IReservationService _service;

        public ReservationController(IReservationService service)
        {
            _service = service;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        [HttpPost]
        public async Task<IActionResult> Reserve([FromBody] CreateReservationDto dto)
        {
            var reservation = await _service.CreateReservation(GetUserId(), dto);
            return Ok(reservation);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Cancel(int id)
        {
            await _service.CancelReservation(id, GetUserId());
            return Ok(new { message = "Reservation cancelled" });
        }

        [HttpGet]
        public async Task<IActionResult> GetUserReservations()
        {
            var reservations = await _service.GetUserReservations(GetUserId());
            return Ok(reservations);
        }
        
    }
}
