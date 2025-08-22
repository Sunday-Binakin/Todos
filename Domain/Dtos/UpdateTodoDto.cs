namespace ToDoApp.Domain.Dtos;

public class UpdateTodoDto
{
    public string Title { get; set; } = null!;
    public bool IsCompleted { get; set; }
    public DateTime? DueDate { get; set; }
}