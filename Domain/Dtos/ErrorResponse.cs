namespace ToDoApp.Domain.Dtos;

public class ErrorResponse
{
    public string Type { get; set; } = null!;
    public string Message { get; set; } = null!;
    public int StatusCode { get; set; }
    public string? StackTrace { get; set; }
}