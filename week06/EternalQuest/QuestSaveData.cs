namespace EternalQuest;

/// <summary>The complete saved state of an Eternal Quest session.</summary>
public sealed class QuestSaveData
{
    public int Score { get; set; }
    public List<GoalSaveData> Goals { get; set; } = [];
}
