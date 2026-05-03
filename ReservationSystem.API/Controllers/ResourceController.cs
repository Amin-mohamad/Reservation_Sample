using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReservationSystem.Core.DTOs;
using ReservationSystem.Core.Entities;
using ReservationSystem.Core.Interfaces;

namespace ReservationSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ResourceController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        private readonly IReservationService _service;
        private readonly IMapper _mapper;

        public ResourceController(IUnitOfWork uow, IReservationService service, IMapper mapper)
        {
            _uow = uow;
            _service = service;
            _mapper = mapper;
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateResourceDto dto)
        {
            var resource = _mapper.Map<Resource>(dto);

            await _uow.Resources.AddAsync(resource);
            await _uow.SaveAsync();

            var result = _mapper.Map<ResourceDto>(resource);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var resources = await _uow.Resources.GetAllAsync();
            return Ok(resources);
        }

        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableResources(DateTime startTime,DateTime endTime)
        {
            var resources = await _service.GetAvailableResources(startTime, endTime);

            return Ok(resources);
        }
    }
}
