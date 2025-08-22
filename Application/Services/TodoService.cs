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
        if (todo == null)
            throw new KeyNotFoundException($"Todo with ID {id} was not found.");
        return new TodoDto
        {
            Id = todo.Id,
            Title = todo.Title,
            IsCompleted = todo.IsCompleted,
            CreatedAt = todo.CreatedAt,
            DueDate = todo.DueDate
        };
    }

    public async Task<(TodoDto Todo, string Message)> CreateTodoAsync(CreateTodoDto todoDto)
    {
        if (string.IsNullOrWhiteSpace(todoDto.Title))
            throw new ArgumentException("Title is required and cannot be empty.", nameof(todoDto.Title));
        if (todoDto.Title.Length > 255)
            throw new ArgumentException("Title cannot exceed 255 characters.", nameof(todoDto.Title));
        if (todoDto.DueDate.HasValue && todoDto.DueDate < DateTime.UtcNow)
            throw new ArgumentException("Due date cannot be in the past.", nameof(todoDto.DueDate));

        var todo = new Todo
        {
            Title = todoDto.Title,
            IsCompleted = todoDto.IsCompleted,
            DueDate = todoDto.DueDate
        };
        await _repository.AddAsync(todo);
        return (
            new TodoDto
            {
                Id = todo.Id,
                Title = todo.Title,
                IsCompleted = todo.IsCompleted,
                CreatedAt = todo.CreatedAt,
                DueDate = todo.DueDate
            },
            "Todo created successfully."
        );
    }

    public async Task<string> UpdateTodoAsync(Guid id, UpdateTodoDto todoDto)
    {
        if (string.IsNullOrWhiteSpace(todoDto.Title))
            throw new ArgumentException("Title is required and cannot be empty.", nameof(todoDto.Title));
        if (todoDto.Title.Length > 255)
            throw new ArgumentException("Title cannot exceed 255 characters.", nameof(todoDto.Title));
        if (todoDto.DueDate.HasValue && todoDto.DueDate < DateTime.UtcNow)
            throw new ArgumentException("Due date cannot be in the past.", nameof(todoDto.DueDate));

        var todo = await _repository.GetByIdAsync(id);
        if (todo == null)
            throw new KeyNotFoundException($"Todo with ID {id} was not found.");

        todo.Title = todoDto.Title;
        todo.IsCompleted = todoDto.IsCompleted;
        todo.DueDate = todoDto.DueDate;
        await _repository.UpdateAsync(todo);
        return "Todo updated successfully.";
    }

    public async Task<string> DeleteTodoAsync(Guid id)
    {
        var todo = await _repository.GetByIdAsync(id);
        if (todo == null)
            throw new KeyNotFoundException($"Todo with ID {id} was not found.");
        await _repository.DeleteAsync(id);
        return "Todo deleted successfully.";
    }
}