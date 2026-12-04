using System;
using System.Collections.Generic;
using System.Diagnostics;

public sealed class ReflectionActivity : Activity
{
    private readonly string[] _prompts =
    {
        "Think of a time when you stood up for someone else.",
        "Think of a time when you did something really difficult.",
        "Think of a time when you helped someone in need.",
        "Think of a time when you did something truly selfless.",
        "Think of a time when you made a positive difference in someone's day."
    };

    private readonly string[] _questions =
    {
        "Why was this experience meaningful to you?",
        "How did you get started?",
        "How did you feel when it was complete?",
        "What made this time different from other times?",
        "What could you learn from this experience?",
        "What did you learn about yourself?",
        "How can you keep this experience in mind in the future?"
    };

    private readonly HashSet<int> _usedPrompts = new HashSet<int>();
    private readonly HashSet<int> _usedQuestions = new HashSet<int>();

    public ReflectionActivity()
        : base(
            "Reflection Activity",
            "Reflect on times in your life when you have shown strength and resilience. Recognize the power you have and how you can use it in other situations.")
    {
    }

    protected override void DoActivity()
    {
        Console.WriteLine("Consider the following prompt:");
        Console.WriteLine($"--- {ChooseUnused(_prompts, _usedPrompts)} ---");
        Console.WriteLine("When you have something in mind, press Enter to continue.");
        Console.ReadLine();

        Stopwatch timer = Stopwatch.StartNew();

        while (timer.Elapsed.TotalSeconds < Duration)
        {
            if (_usedQuestions.Count == _questions.Length)
            {
                _usedQuestions.Clear();
            }

            int index;
            do
            {
                index = Random.Shared.Next(_questions.Length);
            }
            while (!_usedQuestions.Add(index));

            Console.WriteLine($"\n> {_questions[index]}");

            int remaining = Math.Max(
                1,
                (int)Math.Ceiling(Duration - timer.Elapsed.TotalSeconds));
            ShowSpinner(Math.Min(5, remaining));
        }
    }
}
