using OOPPracticeConsole.Application;
using OOPPracticeConsole.Domain;
using OOPPracticeConsole.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using OOPPracticeConsole.Application.Common;

namespace OOPPracticeConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var services = new ServiceCollection();

            //DIコンテナに登録
            services.AddSingleton<ITodoRepository, InMemoryTodoRepository>();

            services.AddTransient<AddTodoUseCase>();
            services.AddTransient<GetTodoUseCase>();
            services.AddTransient<CompleteTodoUseCase>();

            var serviceProvider = services.BuildServiceProvider();

            var addTodo = serviceProvider.GetRequiredService<AddTodoUseCase>();
            var getTodo = serviceProvider.GetRequiredService<GetTodoUseCase>();
            var completeTodo = serviceProvider.GetRequiredService<CompleteTodoUseCase>();

            //DIコンテナを使わない場合↓
            ////Repository作成
            //ITodoRepository todoRepository = new InMemoryTodoRepository();

            ////UseCase作成
            //var addTodo = new AddTodoUseCase(todoRepository);
            //var getTodo = new GetTodoUseCase(todoRepository);
            //var completeTodo = new CompleteTodoUseCase(todoRepository);
            //DIコンテナを使わない場合↑

            //ユースケース実行
            //Todo追加
            Print(addTodo.Execute(1, "買い物に行く"));
            Print(addTodo.Execute(1, "エラーになるはず"));

            //Todoを完了
            Print(completeTodo.Execute(1));
            Print(completeTodo.Execute(999)); //失敗させてみる

            //Todo一覧取得
            var todoItems = getTodo.Execute();
            if(!todoItems.IsSuccess)
            {
                Console.WriteLine($"Error: {todoItems.ErrorMessage}");
                return;
            }

            //結果表示
            foreach (var item in todoItems.Value!) //!でnull出ないことを明示
            {
                Console.WriteLine($"{item.Id}:{item.Title}({item.Status})");
            }
        }

        private static void Print(Result result)
        {
            if(result.IsSuccess)
            {
                Console.WriteLine("OK");
                return;
            }

            Console.WriteLine($"Error: {result.ErrorMessage}");
        }
    }
}
