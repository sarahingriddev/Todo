using Microsoft.JSInterop;
using Todolist.Models;

namespace Todolist.Models
{
    public class TodoItem
    {
        //criei uma classa Títilo que pode ser nula
        public string? Title { get; set; }

        public Guid Id { get; set; } = Guid.NewGuid();

        //criei uma classa IsCompleted que é do tipo boolean
        public bool IsCompleted { get; set; }

        //criei uma classa Status que é do tipo enum TodoStatus
        //setando os status como Todo por padrão
        public  TodoStatus Status { get; set; } = TodoStatus.ToDo;

        //exlcuir tarefa
        public bool IsEditing { get; set; }

       
    }

}
