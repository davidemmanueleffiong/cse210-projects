// W05 Assignment: Explain Inheritance
//
// Inheritance is an object-oriented programming principle that lets a new class derive from an existing base class.
// The child class receives accessible data and behavior from its parent, then can add or specialize features.
// It models an “is-a” relationship: a checklist goal is a goal. Shared features, such as a name or description,
// can be defined once in Goal instead of duplicated in every goal type. This makes code easier to maintain and
// extend. A new subtype can reuse common behavior while implementing its own details. In C#, a derived class
// names the base class after a colon and can call its constructor with base(...). A derived object can be used
// wherever the base type is expected. Inheritance is useful when types truly share a relationship; it is less
// appropriate when unrelated classes only need to reuse a few lines of code.

using System;

public class Goal
{
    private readonly string _name;

    public Goal(string name)
    {
        _name = name;
    }

    public virtual string Describe()
    {
        return $"Goal: {_name}";
    }
}

public class ChecklistGoal : Goal
{
    private readonly int _targetCount;

    public ChecklistGoal(string name, int targetCount) : base(name)
    {
        _targetCount = targetCount;
    }

    public override string Describe()
    {
        return $"{base.Describe()} (complete it {_targetCount} times)";
    }
}

public static class Program
{
    public static void Main(string[] args)
    {
        // A ChecklistGoal can be stored in a Goal variable because it inherits from Goal.
        Goal goal = new ChecklistGoal("Read scriptures", 5);
        Console.WriteLine(goal.Describe());
    }
}