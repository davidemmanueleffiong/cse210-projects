# Eternal Quest

A C# console app for tracking goals and earning points.

## Run

From this folder, run:

```powershell
dotnet run
```

The app saves and loads progress in `eternal_quest.json` in the current working directory.

## Goal types

- **Simple:** complete once and earn points.
- **Eternal:** record repeatedly and earn points each time.
- **Checklist:** earn points each time and a bonus when the target count is reached.

The score also determines the player's level and milestone badges.
