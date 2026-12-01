namespace EternalQuest;

/// <summary>A one-time goal that awards points once when completed.</summary>
public sealed class SimpleGoal : Goal
{
    private bool _isComplete;

    public SimpleGoal(string name, string description, int points, bool isComplete = false)
        : base(name, description, points)
    {
        _isComplete = isComplete;
    }

    public override bool IsComplete => _isComplete;
    public override string GetStatus() => _isComplete ? "Completed" : "Not completed";

    public override int RecordEvent()
    {
        if (_isComplete)
        {
            return 0;
        }

        _isComplete = true;
        return Points;
    }

    public override GoalSaveData ToSaveData() => new()
    {
        Type = "Simple",
        Name = Name,
        Description = Description,
        Points = Points,
        IsComplete = _isComplete
    };
}
