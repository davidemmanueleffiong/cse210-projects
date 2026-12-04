using System;
using System.Diagnostics;

public sealed class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Breathing Activity",
            "This activity will help you relax by guiding you to breathe in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    protected override void DoActivity()
    {
        Stopwatch timer = Stopwatch.StartNew();
        bool inhale = true;

        while (timer.Elapsed.TotalSeconds < Duration)
        {
            int remaining = Math.Max(
                1,
                (int)Math.Ceiling(Duration - timer.Elapsed.TotalSeconds));

            Console.Write(inhale ? "Breathe in... " : "Breathe out... ");
            ShowCountdown(Math.Min(4, remaining));
            inhale = !inhale;
        }
    }
}
