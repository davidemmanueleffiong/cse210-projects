using System;

public sealed class ActivityRecord
{
    public string ActivityName { get; set; } = "";
    public DateTime CompletedAt { get; set; }
    public int DurationInSeconds { get; set; }
}
