namespace ExerciseTracking;

internal static class Program
{
    private static void Main()
    {
        List<Activity> activities =
        [
            new Running(new DateOnly(2022, 11, 3), 30, 5.0),
            new Cycling(new DateOnly(2022, 11, 4), 45, 20.0),
            new Swimming(new DateOnly(2022, 11, 5), 40, 40)
        ];

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
