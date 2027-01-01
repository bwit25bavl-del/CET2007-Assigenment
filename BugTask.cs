namespace CET2007_Assignment;

public class BugTask : WorkItem
{
    public string Severity { get; set; } = "Minor";

    public override string Category => "Bug";

    public override string Describe() => base.Describe() + $" | Severity: {Severity}";
}
