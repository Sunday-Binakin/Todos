namespace ToDoApp.Domain.Dtos;

public class CreateTodoDto
{
    public string Title { get; set; } = null!;
    public bool IsCompleted { get; set; }
    public DateTime? DueDate { get; set; }
}