namespace EternalQuest;

/// <summary>Serializable representation used to persist each concrete goal type.</summary>
public sealed class GoalSaveData
{
    public string Type { get; set; } = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public int Points { get; set; }
    public bool IsComplete { get; set; }
    public int TargetCount { get; set; }
    public int BonusPoints { get; set; }
    public int CompletionCount { get; set; }
}
