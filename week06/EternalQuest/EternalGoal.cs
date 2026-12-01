namespace EternalQuest;

/// <summary>A repeatable goal that awards points every time it is recorded.</summary>
public sealed class EternalGoal : Goal
{
    private int _completionCount;

    public EternalGoal(string name, string description, int points, int completionCount = 0)
        : base(name, description, points)
    {
        _completionCount = Math.Max(0, completionCount);
    }

    public override bool IsComplete => false;
    public override string GetStatus() => $"Recorded {_completionCount} time(s)";

    public override int RecordEvent()
    {
        _completionCount++;
        return Points;
    }

    public override string GetDetailsString() =>
        $"[ ] {Name} ({Description}) — {Points} points each; {_completionCount} recorded";

    public override GoalSaveData ToSaveData() => new()
    {
        Type = "Eternal",
        Name = Name,
        Description = Description,
        Points = Points,
        CompletionCount = _completionCount
    };
}
