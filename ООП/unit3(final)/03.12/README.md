# Task_03_12

C# console app (.NET 8) for task 03.12 "Generics - exercise" from unit 3: generic types (OOP).

## Task

Interfaces `IAnimal` and `IMammal`, classes `Snake`, `Lion`, `Bird` and `ConstrainByInterface<T>` with the rule `where T : IAnimal`.

The program has no input. Output:

```text
Snake has got tail
Lion has got tail and baby_mammal
Bird has got beak
```

The full task is in Classroom, "final tasks(unit 3)".

## How to run

```bash
cd "$HOME/Desktop/Developer/училище/ООП/unit3(final)/03.12"
dotnet run
```

## Structure

- `Task_03_12.csproj` - project file (.NET 8, console app)
- `Program.cs` - start point with the `Main` method
