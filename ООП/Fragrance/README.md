# Fragrance

Console app in C# (.NET 8) for task 03.02 "Fragrance": generic types (OOP).

## Task

- Interface `IFragrance` with `GetAroma()` and `GetLongevity()` (1 to 24 hours).
- Abstract class `Perfume` with `Brand`, `Name`, `Price`, `PrintInfo()` and abstract `GetCategory()`. It does not allow empty brand/name or negative or infinite price.
- `EauDeParfum` with `OilPercentage` from 0 to 100: "Light" under 15, "Medium" from 15 to 20, "Intense" over 20.
- `EauDeToilette` with `IsLimitedEdition`: "Limited edition" or "Standard".
- `PerfumeTester` uses `IFragrance`, but does not inherit `Perfume`. It has `Guid Id`, `Notes` and longevity from 1 to 3 hours.
- Demo with `List<IFragrance>`, sort by longevity, filter over 10 hours, average price of `EauDeParfum` and perfume(s) with highest `OilPercentage`. All with loops, no LINQ.

The task is in Classroom, "task-fragrance".

## How to run

```bash
cd "$HOME/Desktop/Developer/училище/ООП/Fragrance"
dotnet run
```

## Structure

```
Fragrance/
├── Fragrance.csproj   # project settings (net8.0, Exe)
├── Program.cs         # the interface, the classes and the Main start point
└── README.md
```

Folders `bin/` and `obj/` are made when you build and are not in git.
