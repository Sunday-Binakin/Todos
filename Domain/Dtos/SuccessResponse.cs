namespace ToDoApp.Domain.Dtos;

public class SuccessResponse
{
    public string Message { get; set; } = null!;
    public int StatusCode { get; set; }
    public object? Data { get; set; } // Optional: include created/updated data
}