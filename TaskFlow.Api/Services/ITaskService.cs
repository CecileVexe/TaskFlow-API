using TaskFlow.Api.Dtos;

namespace TaskFlow.Api.Services;

public interface ITaskService
{
    Task<List<TaskResponseDto>?> GetAllForProjectAsync(int projectId, string userId);
    Task<TaskResponseDto?> GetByIdAsync(int projectId, int taskId, string userId);
    Task<TaskResponseDto?> CreateAsync(int projectId, CreateTaskDto dto, string userId);
    Task<bool> UpdateAsync(int projectId, int taskId, UpdateTaskDto dto, string userId);
    Task<bool> DeleteAsync(int projectId, int taskId, string userId);
}