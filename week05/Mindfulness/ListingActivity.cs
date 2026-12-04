using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;

public sealed class ListingActivity : Activity
{
    private readonly string[] _prompts =
    {
        "Who are people that you appreciate?",
        "What are personal strengths of yours?",
        "Who are people that you have helped this week?",
        "When have you felt peace or inspiration recently?",
        "Who are some of your personal heroes?"
    };

    private readonly HashSet<int> _usedPrompts = new HashSet<int>();

    public ListingActivity()
        : base(
            "Listing Activity",
            "Reflect on the good things in your life by listing as many things as you can in a certain area.")
    {
    }

    protected override void DoActivity()
    {
        Console.WriteLine("List as many responses as you can to this prompt:");
        Console.WriteLine($"--- {ChooseUnused(_prompts, _usedPrompts)} ---");
        Console.WriteLine("Get ready...");
        ShowCountdown(5);
        Console.WriteLine("Begin listing. Press Enter after each response.");

        int count = 0;
        StringBuilder response = new StringBuilder();
        Stopwatch timer = Stopwatch.StartNew();

        Console.Write("1. ");

        while (timer.Elapsed.TotalSeconds < Duration)
        {
            if (!Console.KeyAvailable)
            {
                Thread.Sleep(50);
                continue;
            }

            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Enter)
            {
                if (!string.IsNullOrWhiteSpace(response.ToString()))
                {
                    count++;
                }

                response.Clear();
                Console.WriteLine();
                Console.Write($"{count + 1}. ");
            }
            else if (key.Key == ConsoleKey.Backspace && response.Length > 0)
            {
                response.Length--;
                Console.Write("\b \b");
            }
            else if (!char.IsControl(key.KeyChar))
            {
                response.Append(key.KeyChar);
                Console.Write(key.KeyChar);
            }
        }

        if (!string.IsNullOrWhiteSpace(response.ToString()))
        {
            count++;
        }

        Console.WriteLine($"\nYou listed {count} item(s).");
    }
}
