using EternalQuest;

// Creativity beyond the core requirements: the quest awards milestone badges and
// displays a level based on the player's lifetime score. These rewards are
// calculated from the score, so they remain consistent after loading a save.
var quest = new GoalManager();
var savePath = Path.Combine(Environment.CurrentDirectory, "eternal_quest.json");

Console.WriteLine("====================================");
Console.WriteLine("         ETERNAL QUEST              ");
Console.WriteLine("====================================");

while (true)
{
    ShowMenu(quest);
    Console.Write("Choose an option: ");
    var choice = Console.ReadLine()?.Trim();

    switch (choice)
    {
        case "1":
            quest.DisplayGoals();
            break;
        case "2":
            quest.DisplayScore();
            break;
        case "3":
            quest.CreateGoal();
            break;
        case "4":
            quest.RecordEvent();
            break;
        case "5":
            quest.Save(savePath);
            break;
        case "6":
            quest.Load(savePath);
            break;
        case "7":
            Console.WriteLine("Keep going. Every good choice counts!");
            return;
        default:
            Console.WriteLine("Please choose a number from 1 to 7.");
            break;
    }

    Console.WriteLine();
}

static void ShowMenu(GoalManager manager)
{
    Console.WriteLine($"\nLevel {manager.Level} | {manager.Score:N0} points | {manager.GetBadgeSummary()}");
    Console.WriteLine("1. List goals");
    Console.WriteLine("2. Show score and achievements");
    Console.WriteLine("3. Create a new goal");
    Console.WriteLine("4. Record a goal event");
    Console.WriteLine("5. Save progress");
    Console.WriteLine("6. Load progress");
    Console.WriteLine("7. Quit");
}
