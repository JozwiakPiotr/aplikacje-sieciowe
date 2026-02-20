using TaskManager.Models;

namespace TaskManager.DTOs;

public record TaskDto(int Id, string Title, string Description, Models.TaskStatus Status, TaskPriority Priority, DateTime CreatedAt, DateTime? DueDate);
public record CreateTaskDto(string Title, string Description, TaskPriority Priority, DateTime? DueDate);
public record UpdateTaskDto(string? Title, string? Description, Models.TaskStatus? Status, TaskPriority? Priority, DateTime? DueDate);
