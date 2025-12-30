using OOPPracticeConsole.Application.Common;
using OOPPracticeConsole.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPPracticeConsole.Application
{
    public class CompleteTodoUseCase
    {
        private readonly ITodoRepository _todoRepository;
        public CompleteTodoUseCase(ITodoRepository todoRepository)
        {
            _todoRepository = todoRepository;
        }

        public Result Execute(int id)
        {
            if (id <= 0)
            {
                return Result.Failure("IDは1以上の整数で指定してください");
            }
            var todoItem = _todoRepository.GetById(id);
            if (todoItem is null)
            {
                return Result.Failure("指定したTodoが見つかりませんでした");
            }

            todoItem.Complete();

            _todoRepository.Update(todoItem);

            return Result.Success();
        }
    }
}
