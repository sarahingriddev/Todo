namespace Todolist.Models;

public class MoveTodoEvent
{
    public TodoItem Item { get; set; } = default!;
    public TodoStatus Status { get; set; }
}
