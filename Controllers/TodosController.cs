using Microsoft.AspNetCore.Mvc;
using ToDoApp.Application.Interfaces;
using ToDoApp.Domain.Dtos;

namespace ToDoApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodosController : ControllerBase
{
    private readonly ITodoService _service;

    public TodosController(ITodoService service)
    {
        _service = service;
    }

    /// <summary>
    /// Gets all todos.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TodoDto>>> GetAll()
    {
        var todos = await _service.GetAllTodosAsync();
        return Ok(todos);
    }

    /// <summary>
    /// Gets a todo by ID.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TodoDto>> GetById(Guid id)
    {
        try
        {
            var todo = await _service.GetTodoByIdAsync(id);
            return Ok(todo);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ErrorResponse
            {
                Type = ex.GetType().Name,
                Message = ex.Message,
                StatusCode = StatusCodes.Status404NotFound
            });
        }
    }

    /// <summary>
    /// Creates a new todo.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SuccessResponse>> Create([FromBody] CreateTodoDto todoDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new ErrorResponse
            {
                Type = "ValidationError",
                Message = "Invalid input data. Please check the provided fields.",
                StatusCode = StatusCodes.Status400BadRequest
            });
        }

        try
        {
            var (createdTodo, message) = await _service.CreateTodoAsync(todoDto);
            var response = new SuccessResponse
            {
                Message = message,
                StatusCode = StatusCodes.Status201Created,
                Data = createdTodo
            };
            return CreatedAtAction(nameof(GetById), new { id = createdTodo.Id }, response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ErrorResponse
            {
                Type = ex.GetType().Name,
                Message = ex.Message,
                StatusCode = StatusCodes.Status400BadRequest
            });
        }
    }

    /// <summary>
    /// Updates an existing todo.
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SuccessResponse>> Update(Guid id, [FromBody] UpdateTodoDto todoDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new ErrorResponse
            {
                Type = "ValidationError",
                Message = "Invalid input data. Please check the provided fields.",
                StatusCode = StatusCodes.Status400BadRequest
            });
        }

        try
        {
            var message = await _service.UpdateTodoAsync(id, todoDto);
            return Ok(new SuccessResponse
            {
                Message = message,
                StatusCode = StatusCodes.Status200OK
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ErrorResponse
            {
                Type = ex.GetType().Name,
                Message = ex.Message,
                StatusCode = StatusCodes.Status400BadRequest
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ErrorResponse
            {
                Type = ex.GetType().Name,
                Message = ex.Message,
                StatusCode = StatusCodes.Status404NotFound
            });
        }
    }

    /// <summary>
    /// Deletes a todo by ID.
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SuccessResponse>> Delete(Guid id)
    {
        try
        {
            var message = await _service.DeleteTodoAsync(id);
            return Ok(new SuccessResponse
            {
                Message = message,
                StatusCode = StatusCodes.Status200OK
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ErrorResponse
            {
                Type = ex.GetType().Name,
                Message = ex.Message,
                StatusCode = StatusCodes.Status404NotFound
            });
        }
    }
}