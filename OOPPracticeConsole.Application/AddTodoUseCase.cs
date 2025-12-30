using OOPPracticeConsole.Domain;
using OOPPracticeConsole.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPPracticeConsole.Application
{
    public class AddTodoUseCase
    {
        private readonly ITodoRepository _todoRepository;
        public AddTodoUseCase(ITodoRepository todoRepository)
        {
            _todoRepository = todoRepository;
        }

        public Result Execute(int id, string title)
        {
            if (id <= 0)
            {
                return Result.Failure("IDは1以上の整数で指定してください");
            }
            if(string.IsNullOrWhiteSpace(title))
            {
                return Result.Failure("タイトルは必須です");
            }

            var exists = _todoRepository.GetById(id) is not null;
            if (exists)
            {
                return Result.Failure("指定したIDのTodoは既に存在します");
            }
            _todoRepository.Add(new TodoItem(id, title));

            return Result.Success();
        }
    }
}
