# Fragrance

Small C# program for task 03.02 "Fragrance".

## Task

- Interface `IFragrance` with `GetAroma()` and `GetLongevity()` (1 to 24 hours).
- Abstract class `Perfume` with `Brand`, `Name`, `Price`, `PrintInfo()` and `GetCategory()`. Brand and name can not be empty. Price can not be negative.
- `EauDeParfum` has `OilPercentage` from 0 to 100. Under 15 is "Light", 15 to 20 is "Medium", over 20 is "Intense".
- `EauDeToilette` has `IsLimitedEdition`. The category is "Limited edition" or "Standard".
- `PerfumeTester` has the interface `IFragrance`, but it is not a `Perfume`. It has `Id`, `Notes` and time from 1 to 3 hours.
- In `Main` we use `List<IFragrance>`. We sort by time, show the ones over 10 hours, find the average price of `EauDeParfum` and the highest `OilPercentage`. Only loops, no LINQ.

The task is in Classroom, "task-fragrance".

## How to run

```bash
cd "$HOME/Desktop/Developer/училище/ООП/Fragrance"
dotnet run
```

## Files

- `Fragrance.csproj` - project settings
- `Program.cs` - all classes and `Main`
