namespace TaskFlow.Api.Models;

public class ProjectEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string OwnerId { get; set; } = string.Empty;
    public AppUser? Owner { get; set; }
    public List<TaskItem> Tasks { get; set; } = new();
}