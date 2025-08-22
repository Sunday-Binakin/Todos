using ToDoApp.Domain.Dtos;

namespace ToDoApp.Application.Interfaces;

public interface ITodoService
{
    Task<IEnumerable<TodoDto>> GetAllTodosAsync();
    Task<TodoDto?> GetTodoByIdAsync(Guid id);
    Task<TodoDto> CreateTodoAsync(CreateTodoDto todoDto);
    Task UpdateTodoAsync(Guid id, UpdateTodoDto todoDto);
    Task DeleteTodoAsync(Guid id);
}