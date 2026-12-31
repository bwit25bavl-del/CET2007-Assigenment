namespace CET2007_Assignment;

public abstract class WorkItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Assignee { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public Priority Priority { get; set; } = Priority.Medium;
    public WorkStatus Status { get; set; } = WorkStatus.ToDo;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Each subclass supplies its own category name
    public abstract string Category { get; }

    public virtual string Describe() =>
        $"[{Id}] {Title} | {Category} | {Priority} | Due {DueDate:yyyy-MM-dd} | {Assignee} | {Status}";

    public bool IsOverdue(DateTime now) =>
        Status != WorkStatus.Done && DueDate.Date < now.Date;
}
