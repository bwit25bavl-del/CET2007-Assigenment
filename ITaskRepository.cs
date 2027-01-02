namespace CET2007_Assignment;

public interface ITaskRepository
{
    List<WorkItem> Load();
    void Save(IEnumerable<WorkItem> items);
}
