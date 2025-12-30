using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPPracticeConsole.Domain
{
    public class TodoItem
    {
        //プロパティにはsetterを公開しないほうがいい
        //これだと外部から自由に変更できてしまうので、Domainが壊れやすい
        //なので、setterをprivateにするか、変更用のメソッドを用意するほうがいい
        public int Id { get; }
        public string Title { get; }
        //Private setにすることで、外部からの変更を防ぐ
        public TodoStatus Status { get; private set; }

        public TodoItem(int id, string title)
        {
            Id = id;
            Title = title;
            Status = TodoStatus.Incomplete;
        }

        //このメソッドで状態変更を管理する
        public void Complete()
        {
            Status = TodoStatus.Complete;
        }
    }
}
