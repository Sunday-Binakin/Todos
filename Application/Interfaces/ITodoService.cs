using ToDoApp.Domain.Dtos;

namespace ToDoApp.Application.Interfaces;

public interface ITodoService
{
    Task<PagedResult<TodoDto>> GetAllTodosAsync(int page, int pageSize);
    Task<TodoDto?> GetTodoByIdAsync(Guid id);
    Task<(TodoDto Todo, string Message)> CreateTodoAsync(CreateTodoDto todoDto);
    Task<string> UpdateTodoAsync(Guid id, UpdateTodoDto todoDto);
    Task<string> DeleteTodoAsync(Guid id);
}