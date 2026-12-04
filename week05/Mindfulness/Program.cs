using System;

public static class Program
{
    // Extra features: prompts cycle without repeats and completed sessions are saved in a history file.
    public static void Main(string[] args)
    {
        MindfulnessProgram program = new MindfulnessProgram();
        program.Run();
    }
}
  