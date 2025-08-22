using ToDoApp.Application.Interfaces;
using ToDoApp.Domain.Dtos;
using ToDoApp.Domain.Entities;
using ToDoApp.Infrastructure.Repositories.Interfaces;

namespace ToDoApp.Application.Services;

public class TodoService : ITodoService
{
    private readonly ITodoRepository _repository;

    public TodoService(ITodoRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<TodoDto>> GetAllTodosAsync()
    {
        var todos = await _repository.GetAllAsync();
        return todos.Select(t => new TodoDto
        {
            Id = t.Id,
            Title = t.Title,
            IsCompleted = t.IsCompleted,
            CreatedAt = t.CreatedAt,
            DueDate = t.DueDate
        });
    }

    public async Task<TodoDto?> GetTodoByIdAsync(Guid id)
    {
        var todo = await _repository.GetByIdAsync(id);
        if (todo == null) return null;
        return new TodoDto
        {
            Id = todo.Id,
            Title = todo.Title,
            IsCompleted = todo.IsCompleted,
            CreatedAt = todo.CreatedAt,
            DueDate = todo.DueDate
        };
    }

    public async Task<TodoDto> CreateTodoAsync(CreateTodoDto todoDto)
    {
        if (string.IsNullOrWhiteSpace(todoDto.Title))
            throw new ArgumentException("Title cannot be empty", nameof(todoDto.Title));

        var todo = new Todo
        {
            Title = todoDto.Title,
            IsCompleted = todoDto.IsCompleted,
            DueDate = todoDto.DueDate
            // CreatedAt is set by DB default
        };
        await _repository.AddAsync(todo);
        return new TodoDto
        {
            Id = todo.Id,
            Title = todo.Title,
            IsCompleted = todo.IsCompleted,
            CreatedAt = todo.CreatedAt,
            DueDate = todo.DueDate
        };
    }

    public async Task UpdateTodoAsync(Guid id, UpdateTodoDto todoDto)
    {
        if (string.IsNullOrWhiteSpace(todoDto.Title))
            throw new ArgumentException("Title cannot be empty", nameof(todoDto.Title));

        var todo = await _repository.GetByIdAsync(id);
        if (todo == null) throw new Exception("Todo not found");

        todo.Title = todoDto.Title;
        todo.IsCompleted = todoDto.IsCompleted;
        todo.DueDate = todoDto.DueDate;
        await _repository.UpdateAsync(todo);
    }

    public async Task DeleteTodoAsync(Guid id)
    {
        var todo = await _repository.GetByIdAsync(id);
        if (todo == null) throw new Exception("Todo not found");
        await _repository.DeleteAsync(id);
    }
}