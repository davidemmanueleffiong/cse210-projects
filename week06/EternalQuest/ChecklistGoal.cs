namespace EternalQuest;

/// <summary>A repeatable goal that pays a bonus when its target is reached.</summary>
public sealed class ChecklistGoal : Goal
{
    private int _targetCount;
    private int _bonusPoints;
    private int _completionCount;

    public ChecklistGoal(string name, string description, int points, int targetCount,
        int bonusPoints, int completionCount = 0)
        : base(name, description, points)
    {
        _targetCount = Math.Max(1, targetCount);
        _bonusPoints = Math.Max(0, bonusPoints);
        _completionCount = Math.Clamp(completionCount, 0, _targetCount);
    }

    public override bool IsComplete => _completionCount >= _targetCount;
    public override string GetStatus() => $"Completed {_completionCount}/{_targetCount} times";

    public override int RecordEvent()
    {
        if (IsComplete)
        {
            return 0;
        }

        _completionCount++;
        return Points + (IsComplete ? _bonusPoints : 0);
    }

    public override string GetDetailsString() =>
        $"{(IsComplete ? "[X]" : "[ ]")} {Name} ({Description}) — {Points} points each; " +
        $"{GetStatus()}; bonus {_bonusPoints} points";

    public override GoalSaveData ToSaveData() => new()
    {
        Type = "Checklist",
        Name = Name,
        Description = Description,
        Points = Points,
        TargetCount = _targetCount,
        BonusPoints = _bonusPoints,
        CompletionCount = _completionCount
    };
}
