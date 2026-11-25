using StudyTracker.Models;
using StudyTracker.ServiceContracts;

namespace StudyTracker.Service;

public class TodoService : ITodoService
{
    public static List<Todo> todos = new List<Todo>();
    public List<Todo> getAllTodos()
    {
        return todos.ToList();
    }
    public Todo? getTodos(int id)
    {
        return todos.Find(x => x.Id == id);
    }
    public List<Todo> getCompletedTodos()
    {
        return todos.Where(x => x.IsCompleted).ToList();
    }
    public List<Todo> getUncompletedTodos()
    {
        return todos.Where(x => x.IsCompleted == false && x.EndingTime > DateTime.Now).ToList();
    }
    public bool Completed(int id)
    {
        Todo? todo = todos.Find(x => x.Id == id);
        if (todo != null)
        {
            todo.IsCompleted = true;
        }
        return false;
    }
}
