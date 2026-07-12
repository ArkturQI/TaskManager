using Application.Dto.ProjectTask;
using Application.DTO.ProjectTask;
using Application.Interfaces;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace TaskManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly IProjectTaskService _taskService;

        public TasksController(IProjectTaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProjectTaskDto>>> GetAll()
        {
            var tasks = await _taskService.GetAllAsync();
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProjectTaskDto>> GetById(int id)
        {
            try
            {
                var task = await _taskService.GetByIdAsync(id);
                return Ok(task);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("by-project/{projectId}")]
        public async Task<ActionResult<List<ProjectTaskDto>>> GetByProject(int projectId)
        {
            var tasks = await _taskService.GetByProjectIdAsync(projectId);
            return Ok(tasks);
        }

        [HttpGet("filtered")]
        public async Task<ActionResult<List<ProjectTaskDto>>> GetFiltered(
            [FromQuery] int? projectId,
            [FromQuery] int? assigneeId,
            [FromQuery] PriorityTask? status,
            [FromQuery] string? sortBy,
            [FromQuery] bool ascending = true)
        {
            var tasks = await _taskService.GetFilteredAsync(projectId, assigneeId, status, sortBy, ascending);
            return Ok(tasks);
        }

        [HttpPost]
        public async Task<ActionResult<CreateProjectTaskDto>> Create([FromBody] CreateProjectTaskDto dto)
        {
            try
            {
                var task = await _taskService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UpdateProjectTaskDto>> Update(int id, [FromBody] UpdateProjectTaskDto dto)
        {
            try
            {
                var task = await _taskService.UpdateAsync(id, dto);
                return Ok(task);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _taskService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}