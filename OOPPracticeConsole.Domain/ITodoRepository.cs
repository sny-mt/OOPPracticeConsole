using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPPracticeConsole.Domain
{
    public interface ITodoRepository
    {
        void Add(TodoItem item);
        TodoItem? GetById(int id);
        IEnumerable<TodoItem> GetAll();
        void Update(TodoItem item);
    }
}
