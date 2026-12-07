namespace ExerciseTracking;

public sealed class Swimming : Activity
{
    private const double LapLengthKm = 0.05;
    private readonly int _laps;

    public Swimming(DateOnly date, int minutes, int laps) : base(date, minutes)
    {
        if (laps <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(laps), "Lap count must be greater than zero.");
        }

        _laps = laps;
    }

    public override double GetDistance() => _laps * LapLengthKm;
    public override double GetSpeed() => GetDistance() / GetMinutes() * 60;
    public override double GetPace() => GetMinutes() / GetDistance();
    protected override string GetActivityName() => "Swimming";
}
