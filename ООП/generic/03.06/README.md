# Task_03_06

Console app in C# (.NET 8) for task 03.06 "Generics exercise": generic types (OOP).

## Task

Interfaces `IAnimal`, `IMammal` and `Animal_food`, classes `Bird` and `Cow` and collection `Generic_class<T>` with read only indexer. All objects are in `Generic_class<IAnimal>` and we go through them with `for`. The type is found with `is Bird` and `is Cow`, and `IsBabyMammal` and `Animal_food` are read only after check with `is`. The task is in Classroom, "Generics tasks".

The program has no input. It shows an empty collection and a wrong index too.

## How to run

```bash
cd "$HOME/Desktop/Developer/училище/ООП/generic/03.06"
dotnet run
```

## Structure

- `Task_03_06.csproj` - project file (.NET 8, console app)
- `Program.cs` - the interfaces, the classes and the `Main` start point
