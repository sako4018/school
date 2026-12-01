# Task_02_09

C# console app (.NET 8) for task 02.09 "ParkingMachine": inheritance (OOP).

## Task

`ParkingEntry` (number, minutes, price), `ParkingMachine` with a list, `Count` and an indexer, and the child classes `ParkingMachineForCar` (3.00 lv./hour) and `ParkingMachineForBus` (6.00 lv./hour). The number is from 1000 to 4999, the stay is from 30 to 180 minutes, and a wrong index throws `ArgumentOutOfRangeException`. In `Main` three random entries are made in each machine. The task is in Classroom, "Задачки закачки".

## How to run

```bash
cd "$HOME/Desktop/Developer/училище/ООП/Inheritance indexers tasks/02.09"
dotnet run
```

## Structure

- `Task_02_09.csproj` - project file (.NET 8, console app)
- `Program.cs` - the classes and the start point `Main`
