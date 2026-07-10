using Application.DTO.Project;
using Application.Interfaces;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace TaskManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProjectDto>>> GetAll(
            DateTime? startDateFrom = null,
            DateTime? startDateTo = null,
            ProjectPriority? priority = null,
            string? sortBy = null,
            bool ascending = true)
        {
            var projects = await _projectService.GetFilteredAsync(
                startDateFrom, startDateTo, priority, sortBy, ascending);
            return Ok(projects);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProjectDto>> GetById(int id)
        {
            var project = await _projectService.GetByIdAsync(id);
            return Ok(project);
        }

        [HttpPost]
        public async Task<ActionResult<ProjectDto>> Create(CreateProjectDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdProject = await _projectService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = createdProject.Id }, createdProject);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProjectDto>> Update(int id, UpdateProjectDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedProject = await _projectService.UpdateAsync(id, dto);
            return Ok(updatedProject);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _projectService.DeleteAsync(id);
            return NoContent();
        }

        [HttpPost("{projectId}/employees/{employeeId}")]
        public async Task<IActionResult> AddEmployee(int projectId, int employeeId)
        {
            await _projectService.AddEmployeeToProjectAsync(projectId, employeeId);
            return Ok();
        }

        [HttpDelete("{projectId}/employees/{employeeId}")]
        public async Task<IActionResult> RemoveEmployee(int projectId, int employeeId)
        {
            await _projectService.RemoveEmployeeFromProjectAsync(projectId, employeeId);
            return Ok();
        }
    }
}