using OOPPracticeConsole.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPPracticeConsole.Infrastructure
{
    public class InMemoryTodoRepository : ITodoRepository
    {
        private readonly List<TodoItem> _items = new();
        public void Add(TodoItem item)
        {
            _items.Add(item);
        }

        public IEnumerable<TodoItem> GetAll()
        {
            //return _items;
            return _items.ToList(); //外部から変更されないようにコピーを返す
        }

        public TodoItem? GetById(int id)
        {
            return _items.FirstOrDefault(x => x.Id == id);
        }

        public void Update(TodoItem item)
        {
            //InMemoryでは参照が同じなので何もしない
        }
    }
}
