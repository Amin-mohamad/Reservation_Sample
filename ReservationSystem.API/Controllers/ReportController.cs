using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReservationSystem.Core.Interfaces;

namespace ReservationSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReportController : ControllerBase
    {
        private readonly IReservationService _service;

        public ReportController(IReservationService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetReport(DateTime startTime,DateTime endTime)
        {
            var report = await _service.GetReport(startTime, endTime);

            return Ok(report);
        }
    }
}
