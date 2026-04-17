using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.API.Application.DTOs.Teams;
using TaskFlow.API.Application.Interfaces.Services;

namespace TaskFlow.API.API.Controllers
{
    [ApiController]
    [Route("api/teams")]
    [Authorize]
    public class TeamsController : BaseController
    {
        private readonly ITeamService _teamService;
        public TeamsController(ITeamService teamService) => _teamService = teamService;

        /// <summary>GET /api/teams — All roles can list teams</summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _teamService.GetAllAsync();
            return Ok(result);
        }

        /// <summary>GET /api/teams/{id}</summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _teamService.GetByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        /// <summary>POST /api/teams — Admin creates team</summary>
        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Create([FromBody] CreateTeamDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _teamService.CreateAsync(dto);
            return result.Success
                ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result)
                : BadRequest(result);
        }

        /// <summary>PUT /api/teams/{id} — Admin updates team</summary>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTeamDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _teamService.UpdateAsync(id, dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>DELETE /api/teams/{id} — Admin deletes team</summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _teamService.DeleteAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }
    }
}
