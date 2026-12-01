using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;

public static class Program
{
    // Extra features: prompts cycle without repeats and completed sessions are saved in a history file.
    public static void Main(string[] args) => new MindfulnessProgram().Run();
}

public abstract class Activity
{
    private readonly string _name;
    private readonly string _description;
    private int _duration;
    protected Activity(string name, string description) { _name = name; _description = description; }
    public int Duration => _duration;
    public void Run()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name}.\n\n{_description}\n");
        _duration = AskForDuration();
        Console.WriteLine("Get ready..."); ShowSpinner(3); Console.WriteLine();
        DoActivity();
        Console.WriteLine("\nWell done!"); ShowSpinner(2); Console.WriteLine();
        Console.WriteLine($"You have completed {_name} for {_duration} seconds."); ShowSpinner(3); Console.WriteLine();
    }
    protected abstract void DoActivity();
    private int AskForDuration()
    {
        while (true)
        {
            Console.Write("How long, in seconds, would you like for your session? ");
            if (int.TryParse(Console.ReadLine(), out int seconds) && seconds > 0) return seconds;
            Console.WriteLine("Please enter a whole number greater than zero.");
        }
    }
    protected void ShowSpinner(int seconds)
    {
        char[] frames = { '|', '/', '-', '\\' }; Stopwatch timer = Stopwatch.StartNew(); int frame = 0;
        while (timer.Elapsed < TimeSpan.FromSeconds(seconds))
        { Console.Write(frames[frame++ % frames.Length]); Thread.Sleep(150); Console.Write("\b \b"); }
    }
    protected void ShowCountdown(int seconds)
    {
        for (int n = seconds; n > 0; n--) { Console.Write($"{n} "); Thread.Sleep(1000); }
        Console.WriteLine();
    }
    protected string ChooseUnused(IReadOnlyList<string> prompts, HashSet<int> used)
    {
        if (used.Count == prompts.Count) used.Clear();
        int index; do { index = Random.Shared.Next(prompts.Count); } while (used.Contains(index));
        used.Add(index); return prompts[index];
    }
}

public sealed class BreathingActivity : Activity
{
    public BreathingActivity() : base("Breathing Activity", "This activity will help you relax by guiding you to breathe in and out slowly. Clear your mind and focus on your breathing.") { }
    protected override void DoActivity()
    {
        Stopwatch timer = Stopwatch.StartNew(); bool inhale = true;
        while (timer.Elapsed.TotalSeconds < Duration)
        {
            int remaining = Math.Max(1, (int)Math.Ceiling(Duration - timer.Elapsed.TotalSeconds));
            Console.Write(inhale ? "Breathe in... " : "Breathe out... ");
            ShowCountdown(Math.Min(4, remaining)); inhale = !inhale;
        }
    }
}

public sealed class ReflectionActivity : Activity
{
    private readonly string[] _prompts = {
        "Think of a time when you stood up for someone else.", "Think of a time when you did something really difficult.",
        "Think of a time when you helped someone in need.", "Think of a time when you did something truly selfless.",
        "Think of a time when you made a positive difference in someone's day."
    };
    private readonly string[] _questions = {
        "Why was this experience meaningful to you?", "How did you get started?", "How did you feel when it was complete?",
        "What made this time different from other times?", "What could you learn from this experience?",
        "What did you learn about yourself?", "How can you keep this experience in mind in the future?"
    };
    private readonly HashSet<int> _usedPrompts = new HashSet<int>();
    private readonly HashSet<int> _usedQuestions = new HashSet<int>();
    public ReflectionActivity() : base("Reflection Activity", "Reflect on times in your life when you have shown strength and resilience. Recognize the power you have and how you can use it in other situations.") { }
    protected override void DoActivity()
    {
        Console.WriteLine("Consider the following prompt:"); Console.WriteLine($"--- {ChooseUnused(_prompts, _usedPrompts)} ---");
        Console.WriteLine("When you have something in mind, press Enter to continue."); Console.ReadLine();
        Stopwatch timer = Stopwatch.StartNew();
        while (timer.Elapsed.TotalSeconds < Duration)
        {
            if (_usedQuestions.Count == _questions.Length) _usedQuestions.Clear();
            int i; do { i = Random.Shared.Next(_questions.Length); } while (!_usedQuestions.Add(i));
            Console.WriteLine($"\n> {_questions[i]}");
            int left = Math.Max(1, (int)Math.Ceiling(Duration - timer.Elapsed.TotalSeconds)); ShowSpinner(Math.Min(5, left));
        }
    }
}

public sealed class ListingActivity : Activity
{
    private readonly string[] _prompts = {
        "Who are people that you appreciate?", "What are personal strengths of yours?",
        "Who are people that you have helped this week?", "When have you felt peace or inspiration recently?",
        "Who are some of your personal heroes?"
    };
    private readonly HashSet<int> _usedPrompts = new HashSet<int>();
    public ListingActivity() : base("Listing Activity", "Reflect on the good things in your life by listing as many things as you can in a certain area.") { }
    protected override void DoActivity()
    {
        Console.WriteLine("List as many responses as you can to this prompt:"); Console.WriteLine($"--- {ChooseUnused(_prompts, _usedPrompts)} ---");
        Console.WriteLine("Get ready..."); ShowCountdown(5); Console.WriteLine("Begin listing. Press Enter after each response.");
        int count = 0; StringBuilder response = new StringBuilder(); Stopwatch timer = Stopwatch.StartNew(); Console.Write("1. ");
        while (timer.Elapsed.TotalSeconds < Duration)
        {
            if (!Console.KeyAvailable) { Thread.Sleep(50); continue; }
            ConsoleKeyInfo key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Enter)
            { if (!string.IsNullOrWhiteSpace(response.ToString())) count++; response.Clear(); Console.WriteLine(); Console.Write($"{count + 1}. "); }
            else if (key.Key == ConsoleKey.Backspace && response.Length > 0) { response.Length--; Console.Write("\b \b"); }
            else if (!char.IsControl(key.KeyChar)) { response.Append(key.KeyChar); Console.Write(key.KeyChar); }
        }
        if (!string.IsNullOrWhiteSpace(response.ToString())) count++;
        Console.WriteLine($"\nYou listed {count} item(s).");
    }
}

public sealed class ActivityRecord
{
    public string ActivityName { get; set; } = "";
    public DateTime CompletedAt { get; set; }
    public int DurationInSeconds { get; set; }
}

public sealed class MindfulnessProgram
{
    private const string HistoryFile = "mindfulness-history.json";
    private readonly List<ActivityRecord> _history = LoadHistory();
    public void Run()
    {
        bool running = true;
        while (running)
        {
            Console.WriteLine("Mindfulness Program\n  1. Start breathing activity\n  2. Start reflection activity\n  3. Start listing activity\n  4. View activity history\n  5. Quit");
            Console.Write("Select a choice from the menu: ");
            switch (Console.ReadLine())
            {
                case "1": RunActivity(new BreathingActivity()); break;
                case "2": RunActivity(new ReflectionActivity()); break;
                case "3": RunActivity(new ListingActivity()); break;
                case "4": DisplayHistory(); break;
                case "5": running = false; break;
                default: Console.WriteLine("Please choose an option from 1 to 5."); break;
            }
            Console.WriteLine();
        }
        SaveHistory(); Console.WriteLine("Your activity history has been saved. Goodbye!");
    }
    private void RunActivity(Activity activity)
    {
        activity.Run();
        _history.Add(new ActivityRecord { ActivityName = activity.GetType().Name.Replace("Activity", " Activity"), CompletedAt = DateTime.Now, DurationInSeconds = activity.Duration });
        SaveHistory();
    }
    private void DisplayHistory()
    {
        if (_history.Count == 0) { Console.WriteLine("No completed activities have been recorded yet."); return; }
        Console.WriteLine("Activity History");
        foreach (ActivityRecord r in _history.OrderByDescending(x => x.CompletedAt))
            Console.WriteLine($"- {r.CompletedAt:g}: {r.ActivityName}, {r.DurationInSeconds} seconds");
    }
    private static List<ActivityRecord> LoadHistory()
    {
        try { if (File.Exists(HistoryFile)) return JsonSerializer.Deserialize<List<ActivityRecord>>(File.ReadAllText(HistoryFile)) ?? new List<ActivityRecord>(); }
        catch (JsonException) { Console.WriteLine("Saved history could not be read; a new history will be started."); }
        catch (IOException) { Console.WriteLine("History file could not be opened; a new history will be started."); }
        return new List<ActivityRecord>();
    }
    private void SaveHistory()
    {
        try { File.WriteAllText(HistoryFile, JsonSerializer.Serialize(_history, new JsonSerializerOptions { WriteIndented = true })); }
        catch (IOException) { Console.WriteLine("Activity history could not be saved."); }
    }
}