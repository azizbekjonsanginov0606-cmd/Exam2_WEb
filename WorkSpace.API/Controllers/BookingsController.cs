using Microsoft.AspNetCore.Mvc;
using WorkSpace.Domain.Entities;
using WorkSpace.Domain.Dtos;
using WorkSpace.Infrastructure.Services;
using WorkSpace.Infrastructure.Interfaces;

namespace WorkSpace.API.Controllers
{
    [ApiController]
    [Route("api/bookings")]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _service;

        public BookingsController(IBookingService service)
        {
            _service = service;
        }

        [HttpGet("company/{companyId}")]
        public async Task<IActionResult> GetCompany(int companyId)
        {
            var data = await _service.GetCompanyBookingsAsync(companyId);
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBookingRequest booking)
        {
            var result = await _service.CreateBookingAsync(booking);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update(int id, string status)
        {
            var result = await _service.UpdateBookingStatusAsync(id,status);;

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteBookingAsync(id);

            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }
    }
}