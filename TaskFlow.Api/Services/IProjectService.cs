using TaskFlow.Api.Dtos;

namespace TaskFlow.Api.Services;

public interface IProjectService
{
    Task<List<ProjectResponseDto>> GetAllForUserAsync(string userId);
    Task<ProjectResponseDto?> GetByIdAsync(int id, string userId);
    Task<ProjectResponseDto> CreateAsync(CreateProjectDto dto, string userId);
    Task<bool> UpdateAsync(int id, UpdateProjectDto dto, string userId);
    Task<bool> DeleteAsync(int id, string userId);
}