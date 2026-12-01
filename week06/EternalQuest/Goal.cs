namespace EternalQuest;

/// <summary>Shared information and behavior for every kind of quest goal.</summary>
public abstract class Goal
{
    private string _name;
    private string _description;
    private int _points;

    protected Goal(string name, string description, int points)
    {
        _name = name;
        _description = description;
        _points = points;
    }

    public string Name => _name;
    public string Description => _description;
    public int Points => _points;

    public abstract bool IsComplete { get; }
    public abstract string GetStatus();
    public abstract int RecordEvent();

    public virtual string GetDetailsString() =>
        $"{(IsComplete ? "[X]" : "[ ]")} {Name} ({Description}) — {Points} points";

    public abstract GoalSaveData ToSaveData();

    public static Goal FromSaveData(GoalSaveData data)
    {
        return data.Type switch
        {
            "Simple" => new SimpleGoal(data.Name, data.Description, data.Points, data.IsComplete),
            "Eternal" => new EternalGoal(data.Name, data.Description, data.Points, data.CompletionCount),
            "Checklist" => new ChecklistGoal(data.Name, data.Description, data.Points,
                data.TargetCount, data.BonusPoints, data.CompletionCount),
            _ => throw new InvalidDataException($"Unknown goal type '{data.Type}'.")
        };
    }
}
