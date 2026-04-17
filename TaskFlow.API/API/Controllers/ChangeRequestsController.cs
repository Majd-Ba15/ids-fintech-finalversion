using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.API.Application.DTOs.ChangeRequests;
using TaskFlow.API.Application.Interfaces.Services;

namespace TaskFlow.API.API.Controllers
{
    [ApiController]
    [Route("api/change-requests")]
    [Authorize]
    public class ChangeRequestsController : BaseController
    {
        private readonly IChangeRequestService _crService;
        public ChangeRequestsController(IChangeRequestService crService) => _crService = crService;

        /// <summary>
        /// GET /api/change-requests
        /// Team Leader sees requests for their team.
        /// Member sees their own submitted requests.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            if (CurrentUserRole == "team_leader" || CurrentUserRole == "admin")
            {
                var result = await _crService.GetForTeamLeaderAsync(CurrentUserId);
                return Ok(result);
            }
            else
            {
                var result = await _crService.GetMyRequestsAsync(CurrentUserId);
                return Ok(result);
            }
        }

        /// <summary>GET /api/change-requests/my — Member's own submitted requests</summary>
        [HttpGet("my")]
        public async Task<IActionResult> GetMy()
        {
            var result = await _crService.GetMyRequestsAsync(CurrentUserId);
            return Ok(result);
        }

        /// <summary>POST /api/change-requests — Member submits a request</summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateChangeRequestDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _crService.CreateAsync(dto, CurrentUserId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// PATCH /api/change-requests/{id}/review — Team Leader approves or rejects
        /// Body: { "decision": "approved" | "rejected" }
        /// </summary>
        [HttpPatch("{id:int}/review")]
        [Authorize(Roles = "admin,team_leader")]
        public async Task<IActionResult> Review(int id, [FromBody] ReviewChangeRequestDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _crService.ReviewAsync(id, dto, CurrentUserId);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
