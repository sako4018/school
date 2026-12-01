# Task_02_09

Small C# program for task 02.09 "ParkingMachine" (inheritance).

## Task

`ParkingEntry` has number, minutes and price. `ParkingMachine` has a list, `Count` and an indexer. The child classes are `ParkingMachineForCar` (3.00 lv. for 1 hour) and `ParkingMachineForBus` (6.00 lv. for 1 hour). The number is from 1000 to 4999. The time is from 30 to 180 minutes. A wrong index gives `ArgumentOutOfRangeException`. In `Main` we make three random entries in each machine. The task is in Classroom, "Задачки закачки".

## How to run

```bash
cd "$HOME/Desktop/Developer/училище/ООП/Inheritance indexers tasks/02.09"
dotnet run
```

## Files

- `Task_02_09.csproj` - project settings
- `Program.cs` - classes and `Main`
