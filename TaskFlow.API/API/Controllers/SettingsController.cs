using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.API.Application.DTOs.Settings;
using TaskFlow.API.Application.Interfaces.Services;

namespace TaskFlow.API.API.Controllers
{
    [ApiController]
    [Route("api/settings")]
    [Authorize]
    public class SettingsController : BaseController
    {
        private readonly ISystemSettingsService _settingsService;
        public SettingsController(ISystemSettingsService settingsService)
            => _settingsService = settingsService;

        /// <summary>GET /api/settings — All roles can read settings</summary>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _settingsService.GetAsync();
            return Ok(result);
        }

        /// <summary>PUT /api/settings — Admin updates settings</summary>
        [HttpPut]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Update([FromBody] UpdateSystemSettingsDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _settingsService.UpdateAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>POST /api/settings/reset — Admin resets to defaults</summary>
        [HttpPost("reset")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Reset()
        {
            var result = await _settingsService.ResetToDefaultsAsync();
            return Ok(result);
        }
    }
}
