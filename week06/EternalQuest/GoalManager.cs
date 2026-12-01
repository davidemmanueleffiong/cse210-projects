using System.Text.Json;

namespace EternalQuest;

/// <summary>Coordinates goals, scoring, achievements, and save/load operations.</summary>
public sealed class GoalManager
{
    private readonly List<Goal> _goals = [];
    private int _score;
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public int Score => _score;
    public int Level => _score / 500 + 1;
    public IReadOnlyList<Goal> Goals => _goals.AsReadOnly();

    public void DisplayGoals()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You do not have any goals yet. Create one to begin your quest.");
            return;
        }

        Console.WriteLine("Your goals:");
        for (var i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void DisplayScore()
    {
        Console.WriteLine($"Score: {_score:N0} points");
        Console.WriteLine($"Level: {Level} (next level at {Level * 500:N0} points)");
        Console.WriteLine($"Achievements: {GetBadgeSummary()}");
    }

    public string GetBadgeSummary()
    {
        var badges = new List<string>();
        if (_score >= 100) badges.Add("First Steps");
        if (_score >= 500) badges.Add("Quest Keeper");
        if (_score >= 1_500) badges.Add("Quest Champion");
        if (_score >= 5_000) badges.Add("Legend");
        return badges.Count == 0 ? "No badges yet" : string.Join(", ", badges);
    }

    public void CreateGoal()
    {
        Console.WriteLine("Goal types: 1. Simple  2. Eternal  3. Checklist");
        var type = ReadChoice("Choose a goal type: ", "1", "2", "3");
        var name = ReadRequiredText("Goal name: ");
        var description = ReadRequiredText("Goal description: ");
        var points = ReadPositiveInt("Points per completion: ");

        Goal goal = type switch
        {
            "1" => new SimpleGoal(name, description, points),
            "2" => new EternalGoal(name, description, points),
            "3" => new ChecklistGoal(name, description, points,
                ReadPositiveInt("How many times to complete it: "),
                ReadNonNegativeInt("Bonus points at completion: ")),
            _ => throw new InvalidOperationException("Unexpected goal type.")
        };

        _goals.Add(goal);
        Console.WriteLine($"Added goal: {goal.Name}");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("Create a goal before recording progress.");
            return;
        }

        DisplayGoals();
        var index = ReadIntInRange($"Which goal did you complete (1-{_goals.Count})? ", 1, _goals.Count) - 1;
        var goal = _goals[index];
        if (goal.IsComplete)
        {
            Console.WriteLine($"'{goal.Name}' is already complete. No points were added.");
            return;
        }

        var previousLevel = Level;
        var earned = goal.RecordEvent();
        _score += earned;
        Console.WriteLine($"Recorded '{goal.Name}'. You earned {earned:N0} points!");
        if (goal.IsComplete)
        {
            Console.WriteLine("Goal complete!");
        }
        if (Level > previousLevel)
        {
            Console.WriteLine($"Level up! You reached level {Level}.");
        }
    }

    public void Save(string path)
    {
        try
        {
            var data = new QuestSaveData
            {
                Score = _score,
                Goals = _goals.Select(goal => goal.ToSaveData()).ToList()
            };
            File.WriteAllText(path, JsonSerializer.Serialize(data, JsonOptions));
            Console.WriteLine($"Progress saved to {Path.GetFullPath(path)}");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"Could not save progress: {exception.Message}");
        }
    }

    public void Load(string path)
    {
        if (!File.Exists(path))
        {
            Console.WriteLine($"No save file found at {Path.GetFullPath(path)}.");
            return;
        }

        try
        {
            var json = File.ReadAllText(path);
            var data = JsonSerializer.Deserialize<QuestSaveData>(json, JsonOptions)
                ?? throw new InvalidDataException("The save file is empty or invalid.");
            if (data.Score < 0 || data.Goals is null)
            {
                throw new InvalidDataException("The save file contains invalid quest data.");
            }

            var loadedGoals = data.Goals.Select(Goal.FromSaveData).ToList();
            _goals.Clear();
            _goals.AddRange(loadedGoals);
            _score = data.Score;
            Console.WriteLine($"Loaded {_goals.Count} goal(s) and {_score:N0} points.");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException
                                           or JsonException or InvalidDataException or ArgumentException)
        {
            Console.WriteLine($"Could not load progress: {exception.Message}");
        }
    }

    private static string ReadChoice(string prompt, params string[] choices)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine()?.Trim();
            if (input is not null && choices.Contains(input)) return input;
            Console.WriteLine($"Choose one of: {string.Join(", ", choices)}.");
        }
    }

    private static string ReadRequiredText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(input)) return input;
            Console.WriteLine("Please enter a value.");
        }
    }

    private static int ReadPositiveInt(string prompt) => ReadIntInRange(prompt, 1, int.MaxValue);
    private static int ReadNonNegativeInt(string prompt) => ReadIntInRange(prompt, 0, int.MaxValue);

    private static int ReadIntInRange(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out var value) && value >= minimum && value <= maximum)
            {
                return value;
            }
            Console.WriteLine(minimum == maximum
                ? $"Enter {minimum}."
                : $"Enter a whole number from {minimum} to {maximum}.");
        }
    }
}
