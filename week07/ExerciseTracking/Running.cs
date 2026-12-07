namespace ExerciseTracking;

public sealed class Running : Activity
{
    private readonly double _distanceKm;

    public Running(DateOnly date, int minutes, double distanceKm) : base(date, minutes)
    {
        if (distanceKm <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(distanceKm), "Distance must be greater than zero.");
        }

        _distanceKm = distanceKm;
    }

    public override double GetDistance() => _distanceKm;
    public override double GetSpeed() => GetDistance() / GetMinutes() * 60;
    public override double GetPace() => GetMinutes() / GetDistance();
    protected override string GetActivityName() => "Running";
}
