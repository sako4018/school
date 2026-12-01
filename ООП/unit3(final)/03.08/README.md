# Task_03_08

C# console app (.NET 8) for task 03.08 "Employees and students" from unit 3: generic types (OOP).

## Task

Interfaces `IPerson` and `IEmployee`, classes `HeadTeacher`, `Teacher`, `Staff`, `Student` and collection `Persons<T>`.

The program puts the employees and the student in `Persons<IPerson>` and prints them. Employee data (`ID`, `Salary`, `Experience`) and student data (`Grade`) are taken with `is`. The full task is in Classroom, "final tasks(unit 3)".

## How to run

```bash
cd "$HOME/Desktop/Developer/училище/ООП/unit3(final)/03.08"
dotnet run
```

## Structure

- `Task_03_08.csproj` - project file (.NET 8, console app)
- `Program.cs` - start point with the `Main` method
