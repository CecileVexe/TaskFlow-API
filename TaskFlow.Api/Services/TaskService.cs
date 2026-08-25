using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using TaskFlow.Api.Data;
using TaskFlow.Api.Dtos;
using TaskFlow.Api.Models;

namespace TaskFlow.Api.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    public TaskService(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    private Task<bool> ProjectBelongsToUserAsync(int projectId, string userId) =>
        _context.Projects.AnyAsync(p => p.Id == projectId && p.OwnerId == userId);

    public async Task<List<TaskResponseDto>?> GetAllForProjectAsync(int projectId, string userId)
    {
        if (!await ProjectBelongsToUserAsync(projectId, userId))
            return null;

        var tasks = await _context.Tasks
            .Include(t => t.AssignedTo)
            .Where(t => t.ProjectId == projectId)
            .ToListAsync();

        return _mapper.Map<List<TaskResponseDto>>(tasks);
    }

    public async Task<TaskResponseDto?> GetByIdAsync(int projectId, int taskId, string userId)
    {
         if (!await ProjectBelongsToUserAsync(projectId, userId))
            return null;

        var task = await _context.Tasks
            .Include(t => t.AssignedTo)
            .FirstOrDefaultAsync(t => t.Id == taskId && t.ProjectId == projectId);

        return task is null ? null : _mapper.Map<TaskResponseDto>(task);
    }

    public async Task<TaskResponseDto?> CreateAsync(int projectId, CreateTaskDto dto, string userId)
    {
        if (!await ProjectBelongsToUserAsync(projectId, userId))
            return null;

        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            Priority= dto.Priority,
            DueDate = dto.DueDate,
            ProjectId = projectId
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        return _mapper.Map<TaskResponseDto>(task);
    }

    public async Task<bool> UpdateAsync(int projectId, int taskId, UpdateTaskDto dto, string userId)
{
    if (!await ProjectBelongsToUserAsync(projectId, userId))
        return false;

    var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.ProjectId == projectId);
    if (task is null) return false;

    if (dto.Title is not null) task.Title = dto.Title;
    if (dto.Description is not null) task.Description = dto.Description;
    if (dto.Status is not null) task.Status = dto.Status.Value;
    if (dto.Priority is not null) task.Priority = dto.Priority.Value;
    if (dto.DueDate is not null) task.DueDate = dto.DueDate;
    if (dto.AssignedToId is not null) task.AssignedToId = dto.AssignedToId;

    await _context.SaveChangesAsync();
    return true;
}

    public async Task<bool> DeleteAsync(int projectId, int taskId, string userId)
    {
        if (!await ProjectBelongsToUserAsync(projectId, userId))
            return false;
        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.ProjectId == projectId);
        if (task is null) return false;

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();
        return true;
    }
}