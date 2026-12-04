using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

public sealed class MindfulnessProgram
{
    private const string HistoryFile = "mindfulness-history.json";
    private readonly List<ActivityRecord> _history = LoadHistory();

    public void Run()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine(
                "Mindfulness Program\n" +
                "  1. Start breathing activity\n" +
                "  2. Start reflection activity\n" +
                "  3. Start listing activity\n" +
                "  4. View activity history\n" +
                "  5. Quit");
            Console.Write("Select a choice from the menu: ");

            switch (Console.ReadLine())
            {
                case "1":
                    RunActivity(new BreathingActivity());
                    break;
                case "2":
                    RunActivity(new ReflectionActivity());
                    break;
                case "3":
                    RunActivity(new ListingActivity());
                    break;
                case "4":
                    DisplayHistory();
                    break;
                case "5":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Please choose an option from 1 to 5.");
                    break;
            }

            Console.WriteLine();
        }

        SaveHistory();
        Console.WriteLine("Your activity history has been saved. Goodbye!");
    }

    private void RunActivity(Activity activity)
    {
        activity.Run();

        _history.Add(new ActivityRecord
        {
            ActivityName = activity.GetType().Name.Replace("Activity", " Activity"),
            CompletedAt = DateTime.Now,
            DurationInSeconds = activity.Duration
        });

        SaveHistory();
    }

    private void DisplayHistory()
    {
        if (_history.Count == 0)
        {
            Console.WriteLine("No completed activities have been recorded yet.");
            return;
        }

        Console.WriteLine("Activity History");

        foreach (ActivityRecord record in _history.OrderByDescending(item => item.CompletedAt))
        {
            Console.WriteLine(
                $"- {record.CompletedAt:g}: {record.ActivityName}, {record.DurationInSeconds} seconds");
        }
    }

    private static List<ActivityRecord> LoadHistory()
    {
        try
        {
            if (File.Exists(HistoryFile))
            {
                return JsonSerializer.Deserialize<List<ActivityRecord>>(File.ReadAllText(HistoryFile))
                    ?? new List<ActivityRecord>();
            }
        }
        catch (JsonException)
        {
            Console.WriteLine("Saved history could not be read; a new history will be started.");
        }
        catch (IOException)
        {
            Console.WriteLine("History file could not be opened; a new history will be started.");
        }

        return new List<ActivityRecord>();
    }

    private void SaveHistory()
    {
        try
        {
            string json = JsonSerializer.Serialize(
                _history,
                new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(HistoryFile, json);
        }
        catch (IOException)
        {
            Console.WriteLine("Activity history could not be saved.");
        }
    }
}
