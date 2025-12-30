using OOPPracticeConsole.Application.Common;
using OOPPracticeConsole.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPPracticeConsole.Application
{
    public class GetTodoUseCase
    {
        private readonly ITodoRepository _todoRepository;
        public GetTodoUseCase(ITodoRepository todoRepository)
        {
            _todoRepository = todoRepository;
        }

        public Result<IReadOnlyList<TodoItem>> Execute()
        {
            var items = _todoRepository.GetAll().ToList();
            return Result<IReadOnlyList<TodoItem>>.Success(items);
        }
    }
}
