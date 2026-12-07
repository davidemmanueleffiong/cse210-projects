namespace ExerciseTracking;

public sealed class Cycling : Activity
{
    private readonly double _speedKph;

    public Cycling(DateOnly date, int minutes, double speedKph) : base(date, minutes)
    {
        if (speedKph <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(speedKph), "Speed must be greater than zero.");
        }

        _speedKph = speedKph;
    }

    public override double GetDistance() => _speedKph * GetMinutes() / 60;
    public override double GetSpeed() => _speedKph;
    public override double GetPace() => 60 / GetSpeed();
    protected override string GetActivityName() => "Cycling";
}
