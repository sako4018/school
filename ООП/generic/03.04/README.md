# Task_03_04

Console app in C# (.NET 8) for task 03.04 "Animal farm": generic types (OOP).

## Task

Abstract class `Animal` with `Count`, `Name` and `FoodGrams`, child classes `Bird`, `Cow`, `Rabbit` and collection `Animal_Farms<T> where T : Animal`. The program reads the number of birds, cows and rabbits (with `int.TryParse`, it does not accept negative or not number values) and shows the daily food for each type and the total in grams. The task is in Classroom, "Generics tasks".

## How to run

```bash
cd "$HOME/Desktop/Developer/училище/ООП/generic/03.04"
dotnet run
```

Example: input `2`, `3`, `4` gives `Bird: 907 g`, `Cow: 6000 g`, `Rabbit: 400 g`, `Total: 7307 g`.

## Structure

- `Task_03_04.csproj` - project file (.NET 8, console app)
- `Program.cs` - the classes and the `Main` start point
