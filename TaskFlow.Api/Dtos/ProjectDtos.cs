using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Api.Dtos;

public record ProjectResponseDto(int Id, string Name, string? Description, DateTime CreatedAt, int TaskCount);

public record CreateProjectDto( [Required, MaxLength(100)] string Name, [MaxLength(500)] string? Description);

public record UpdateProjectDto(string? Name, string? Description);