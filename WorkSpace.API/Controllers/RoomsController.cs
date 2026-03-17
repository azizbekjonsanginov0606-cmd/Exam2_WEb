using Microsoft.AspNetCore.Mvc;
using WorkSpace.Domain.Entities;
using WorkSpace.Infrastructure.Interfaces;

namespace WorkSpace.API.Controllers
{
    [ApiController]
    [Route("api/rooms")]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomService _service;

        public RoomsController(IRoomService service)
        {
            _service = service;
        }

        [HttpGet("company/{companyId}")]
    public async Task<IActionResult> GetByCompany(int companyId)
    {
        var data = await _service.GetByIdAsync(companyId);
        return Ok(data);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Room room)
    {
        var result = await _service.CreateAsync(room);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update(int id, Room room)
    {
        var result = await _service.UpdateAsync(id,room);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);

        if (!result.Success)
            return NotFound(result);

        return Ok(result);
    }
    }
}