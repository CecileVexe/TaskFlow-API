using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskFlow.Api.Dtos;
using TaskFlow.Api.Services;

namespace TaskFlow.Api.Controllers;

[ApiController]
[Route("api/projects/{projectId}/tasks")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    public TasksController(ITaskService taskService) => _taskService = taskService;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<ActionResult<List<TaskResponseDto>>> GetAll(int projectId)
       {
        var tasks = await _taskService.GetAllForProjectAsync(projectId, UserId);
        return tasks is null ? NotFound() : Ok(tasks);
    }

   [HttpGet("{taskId}")]
    public async Task<ActionResult<TaskResponseDto>> GetById(int projectId, int taskId)
    {
        var task = await _taskService.GetByIdAsync(projectId, taskId, UserId);
        return task is null ? NotFound() : Ok(task);
    }

    [HttpPost]
    public async Task<ActionResult<TaskResponseDto>> Create(int projectId, CreateTaskDto dto)
    {
        var created = await _taskService.CreateAsync(projectId, dto, UserId);
        if (created is null) return NotFound();
        return CreatedAtAction(nameof(GetById), new { projectId, taskId = created.Id }, created);
    }

    [HttpPatch("{taskId}")]
    public async Task<IActionResult> Update(int projectId, int taskId, UpdateTaskDto dto)
    {
        var success = await _taskService.UpdateAsync(projectId, taskId, dto, UserId);
        return success ? NoContent() : NotFound();
    }

    [HttpDelete("{taskId}")]
    public async Task<IActionResult> Delete(int projectId, int taskId)
    {
        var success = await _taskService.DeleteAsync(projectId, taskId, UserId);
        return success ? NoContent() : NotFound();
    }
}