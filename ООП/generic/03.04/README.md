# Task_03_04

Small C# program for task 03.04 "Animal farm" (generics).

## Task

Abstract class `Animal` with `Count`, `Name` and `FoodGrams`. Child classes are `Bird`, `Cow` and `Rabbit`. The collection is `Animal_Farms<T> where T : Animal`. The program asks for the number of birds, cows and rabbits. It does not take negative numbers or letters. Then it shows the food for each animal and the total in grams. The task is in Classroom, "Generics tasks".

## How to run

```bash
cd "$HOME/Desktop/Developer/училище/ООП/generic/03.04"
dotnet run
```

Example: input `2`, `3`, `4` gives `Bird: 907 g`, `Cow: 6000 g`, `Rabbit: 400 g`, `Total: 7307 g`.

## Files

- `Task_03_04.csproj` - project settings
- `Program.cs` - classes and `Main`
