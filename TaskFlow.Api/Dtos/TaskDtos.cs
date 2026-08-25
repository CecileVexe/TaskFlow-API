using System.ComponentModel.DataAnnotations;
using TaskFlow.Api.Models;

namespace TaskFlow.Api.Dtos;

public record TaskResponseDto(
    int Id, string Title, string? Description,
    Models.TaskStatus Status, TaskPriority Priority,
    DateTime? DueDate, string? AssignedToId, string? AssignedToName);

public record CreateTaskDto( [Required, MaxLength(150)]
    string Title,

    [MaxLength(1000)]
    string? Description,

    [Required, EnumDataType(typeof(TaskPriority))]
    TaskPriority Priority,

    DateTime? DueDate);

public record UpdateTaskDto(
    [MaxLength(150)]
    string? Title,

    [MaxLength(1000)]
    string? Description,

    [EnumDataType(typeof(Models.TaskStatus))]
    Models.TaskStatus? Status,

    [EnumDataType(typeof(TaskPriority))]
    TaskPriority? Priority,

    DateTime? DueDate,

    string? AssignedToId
);