using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.API.Application.Interfaces.Services;

namespace TaskFlow.API.API.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    [Authorize]
    public class DashboardController : BaseController
    {
        private readonly IDashboardService _dashboardService;
        public DashboardController(IDashboardService dashboardService)
            => _dashboardService = dashboardService;

        /// <summary>
        /// GET /api/dashboard
        /// Returns the correct dashboard based on the caller's role.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetDashboard([FromQuery] DateTime? weekStart)
        {
            return CurrentUserRole switch
            {
                "admin" => Ok(await _dashboardService.GetAdminDashboardAsync()),
                "team_leader" => Ok(await _dashboardService.GetTeamLeaderDashboardAsync(
                    CurrentUserId, weekStart)),
                _ => Ok(await _dashboardService.GetMemberDashboardAsync(CurrentUserId))
            };
        }

        /// <summary>GET /api/dashboard/admin — Admin dashboard explicitly</summary>
        [HttpGet("admin")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetAdminDashboard()
        {
            var result = await _dashboardService.GetAdminDashboardAsync();
            return Ok(result);
        }

        /// <summary>
        /// GET /api/dashboard/team-leader — Team leader dashboard
        /// Optional ?weekStart=2026-03-15
        /// </summary>
        [HttpGet("team-leader")]
        [Authorize(Roles = "admin,team_leader")]
        public async Task<IActionResult> GetTeamLeaderDashboard([FromQuery] DateTime? weekStart)
        {
            var result = await _dashboardService.GetTeamLeaderDashboardAsync(
                CurrentUserId, weekStart);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>GET /api/dashboard/member — Member dashboard</summary>
        [HttpGet("member")]
        public async Task<IActionResult> GetMemberDashboard()
        {
            var result = await _dashboardService.GetMemberDashboardAsync(CurrentUserId);
            return Ok(result);
        }
    }
}
