using TodoAPI.Models;
using System.Collections.Generic;

namespace TodoAPI.Interfaces
{
    public interface ITodoService
    {
        IEnumerable<TodoItem> GetAll();
        TodoItem Add(TodoItem item);
    }
}
