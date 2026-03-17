using Microsoft.AspNetCore.Mvc;
using WorkSpace.Domain.Entities;
using WorkSpace.Infrastructure.Interfaces;
using WorkSpace.Infrastructure.Services;

namespace WorkSpace.API.Controllers
{
    [ApiController]
    [Route("api/workspaces")]
    public class WorkspacesController : ControllerBase
    {
        private readonly IWorkspaceService _service;

        public WorkspacesController(IWorkspaceService service)
        {
            _service = service;
        }

        [HttpGet("room/{roomId}")]
    public async Task<IActionResult> GetByRoom(int roomId)
    {
        var data = await _service.GetByRoomAsync(roomId);
        return Ok(data);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Workspace workspace)
    {
        var result = await _service.CreateAsync(workspace);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update(int id ,Workspace workspace)
    {
        var result = await _service.UpdateAsync(id,workspace);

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