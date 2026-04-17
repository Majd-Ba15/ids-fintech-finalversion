using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.API.Application.DTOs.Users;
using TaskFlow.API.Application.Interfaces.Services;

namespace TaskFlow.API.API.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize]
    public class UsersController : BaseController
    {
        private readonly IUserService _userService;
        public UsersController(IUserService userService) => _userService = userService;

        /// <summary>GET /api/users — Admin only. Optional ?role=&search=</summary>
        [HttpGet]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? role,
            [FromQuery] string? search)
        {
            var result = await _userService.GetAllAsync(role, search);
            return Ok(result);
        }

        /// <summary>GET /api/users/stats — Role counts for User Management header</summary>
        [HttpGet("stats")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetStats()
        {
            var result = await _userService.GetStatsAsync();
            return Ok(result);
        }

        /// <summary>GET /api/users/{id}</summary>
        [HttpGet("{id:int}")]
        [Authorize(Roles = "admin,team_leader")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _userService.GetByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        /// <summary>GET /api/users/me — Current logged-in user profile</summary>
        [HttpGet("me")]
        public async Task<IActionResult> GetMe()
        {
            var result = await _userService.GetByIdAsync(CurrentUserId);
            return result.Success ? Ok(result) : NotFound(result);
        }

        /// <summary>POST /api/users — Admin creates a user (with temp password)</summary>
        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _userService.CreateAsync(dto);
            return result.Success ? CreatedAtAction(nameof(GetById),
                new { id = result.Data!.Id }, result) : BadRequest(result);
        }

        /// <summary>PUT /api/users/{id} — Admin updates user</summary>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUserDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _userService.UpdateAsync(id, dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>DELETE /api/users/{id} — Admin soft-deletes user</summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _userService.DeleteAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }
    }
}
