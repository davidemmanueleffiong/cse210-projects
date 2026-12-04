using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

public abstract class Activity
{
    private readonly string _name;
    private readonly string _description;
    private int _duration;

    protected Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    public int Duration => _duration;

    public void Run()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name}.\n\n{_description}\n");

        _duration = AskForDuration();

        Console.WriteLine("Get ready...");
        ShowSpinner(3);
        Console.WriteLine();

        DoActivity();

        Console.WriteLine("\nWell done!");
        ShowSpinner(2);
        Console.WriteLine();
        Console.WriteLine($"You have completed {_name} for {_duration} seconds.");
        ShowSpinner(3);
        Console.WriteLine();
    }

    protected abstract void DoActivity();

    private int AskForDuration()
    {
        while (true)
        {
            Console.Write("How long, in seconds, would you like for your session? ");

            if (int.TryParse(Console.ReadLine(), out int seconds) && seconds > 0)
            {
                return seconds;
            }

            Console.WriteLine("Please enter a whole number greater than zero.");
        }
    }

    protected void ShowSpinner(int seconds)
    {
        char[] frames = { '|', '/', '-', '\\' };
        Stopwatch timer = Stopwatch.StartNew();
        int frame = 0;

        while (timer.Elapsed < TimeSpan.FromSeconds(seconds))
        {
            Console.Write(frames[frame++ % frames.Length]);
            Thread.Sleep(150);
            Console.Write("\b \b");
        }
    }

    protected void ShowCountdown(int seconds)
    {
        for (int number = seconds; number > 0; number--)
        {
            Console.Write($"{number} ");
            Thread.Sleep(1000);
        }

        Console.WriteLine();
    }

    protected string ChooseUnused(IReadOnlyList<string> prompts, HashSet<int> used)
    {
        if (used.Count == prompts.Count)
        {
            used.Clear();
        }

        int index;
        do
        {
            index = Random.Shared.Next(prompts.Count);
        }
        while (used.Contains(index));

        used.Add(index);
        return prompts[index];
    }
}
