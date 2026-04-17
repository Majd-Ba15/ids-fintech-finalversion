using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.API.Application.DTOs.Tasks;
using TaskFlow.API.Application.Interfaces.Services;

namespace TaskFlow.API.API.Controllers
{
    [ApiController]
    [Route("api/tasks")]
    [Authorize]
    public class TasksController : BaseController
    {
        private readonly ITaskService _taskService;
        public TasksController(ITaskService taskService) => _taskService = taskService;

        /// <summary>
        /// GET /api/tasks
        /// Query params: status, priority, complexity, assignedToId, teamId, search, weekStart, weekEnd
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] TaskFilterDto filter)
        {
            // Members can only see their own tasks
            if (CurrentUserRole == "member")
                filter.AssignedToId = CurrentUserId;

            var result = await _taskService.GetAllAsync(filter);
            return Ok(result);
        }

        /// <summary>GET /api/tasks/my — Current member's tasks</summary>
        [HttpGet("my")]
        public async Task<IActionResult> GetMyTasks()
        {
            var result = await _taskService.GetMyTasksAsync(CurrentUserId);
            return Ok(result);
        }

        /// <summary>GET /api/tasks/{id}</summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _taskService.GetByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        /// <summary>
        /// GET /api/tasks/weight-preview
        /// ?priority=high&complexity=complex&effort=16
        /// Shows calculated weight before task creation
        /// </summary>
        [HttpGet("weight-preview")]
        public async Task<IActionResult> WeightPreview(
            [FromQuery] string priority   = "medium",
            [FromQuery] string complexity = "medium",
            [FromQuery] double effort     = 8)
        {
            var result = await _taskService.PreviewWeightAsync(priority, complexity, effort);
            return Ok(result);
        }

        /// <summary>POST /api/tasks — Team Leader creates task</summary>
        [HttpPost]
        [Authorize(Roles = "admin,team_leader")]
        public async Task<IActionResult> Create([FromBody] CreateTaskDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _taskService.CreateAsync(dto, CurrentUserId);
            return result.Success
                ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result)
                : BadRequest(result);
        }

        /// <summary>PUT /api/tasks/{id} — Team Leader updates task</summary>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "admin,team_leader")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _taskService.UpdateAsync(id, dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// PATCH /api/tasks/{id}/status — Member updates their own task status
        /// Body: { "status": "in_progress" | "done" | "blocked" }
        /// </summary>
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _taskService.UpdateStatusAsync(id, dto.Status);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>PATCH /api/tasks/{id}/acknowledge — Member acknowledges assigned task</summary>
        [HttpPatch("{id:int}/acknowledge")]
        public async Task<IActionResult> Acknowledge(int id)
        {
            var result = await _taskService.AcknowledgeAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        /// <summary>DELETE /api/tasks/{id} — Admin or Team Leader</summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "admin,team_leader")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _taskService.DeleteAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }
    }
}
