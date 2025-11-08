using TodoAPI.Models;
using TodoAPI.Interfaces;
using System.Collections.Generic;

namespace TodoAPI.Services
{
    public class TodoService : ITodoService
    {
        private readonly List<TodoItem> _items = new();
        public IEnumerable<TodoItem> GetAll() => _items;
        public TodoItem Add(TodoItem item)
        {
            item.Id = _items.Count + 1;
            _items.Add(item);
            return item;
        }
    }
}
