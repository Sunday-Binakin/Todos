using System;
using System.Collections.Generic;

namespace ToDoApp.Domain.Entities;

public partial class Todo
{
    public Guid Id { get; set; }

    public string Title { get; set; } = null!;

    public bool IsCompleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? DueDate { get; set; }
}
