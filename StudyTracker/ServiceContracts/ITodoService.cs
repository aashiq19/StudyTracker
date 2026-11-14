using StudyTracker.Models;

namespace StudyTracker.ServiceContracts;

public interface ITodoService
{
    public List<Todo> getAllTodos();
    public Todo? getTodos(int id);
    public List<Todo> getCompletedTodos();
    public List<Todo> getUncompletedTodos();
    public bool Completed(int id);
}
