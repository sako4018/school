# Task_03_06

Small C# program for task 03.06 "Generics exercise".

## Task

Interfaces `IAnimal`, `IMammal` and `Animal_food`. Classes `Bird` and `Cow`. Collection `Generic_class<T>` with an indexer that only reads. All animals are in `Generic_class<IAnimal>` and we go through them with `for`. We check the type with `is`, then we change it to `IMammal` or `Animal_food` to read the data. The task is in Classroom, "Generics tasks".

The program has no input. It also shows an empty collection and a wrong index.

## How to run

```bash
cd "$HOME/Desktop/Developer/училище/ООП/generic/03.06"
dotnet run
```

## Files

- `Task_03_06.csproj` - project settings
- `Program.cs` - interfaces, classes and `Main`
