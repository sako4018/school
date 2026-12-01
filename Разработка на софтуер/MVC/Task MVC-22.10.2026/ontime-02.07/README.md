# OnTime

Small MVC program for the task "On time for the exam" (ontime-02.07).

The program reads the exam hour and minute and the arrive hour and minute (4 whole numbers, each on a new line). It shows if the student is early, on time or late.

| When | First line |
| --- | --- |
| Arrives after the start | Late |
| At the start or up to 30 minutes before | On time |
| More than 30 minutes before | Early |

If the difference is not 0, there is a second line: `mm minutes before/after the start` (under one hour) or `hh:mm hours before/after the start` (one hour or more). If the hour or the minute is wrong, it shows `Wrong input!`.

## How to run

```bash
cd "$HOME/Desktop/Developer/училище/Разработка на софтуер/MVC/Task MVC-22.10.2026/ontime-02.07/OnTime"
dotnet run
```

## Example

| Input | Output |
| --- | --- |
| 9, 30, 9, 50 | Late<br>20 minutes after the start |
| 9, 00, 8, 30 | On time<br>30 minutes before the start |
| 16, 00, 15, 00 | Early<br>1:00 hours before the start |
| 9, 00, 10, 30 | Late<br>1:30 hours after the start |
| 10, 00, 10, 00 | On time |

## Files

- `OnTime/Models/Model.cs` - data, check (`IsValid`) and calculation (`Calculate`)
- `OnTime/Views/View.cs` - reads from the console (`GetValues`) and shows the result (`ShowVal`, `ShowError`)
- `OnTime/Controllers/Controller.cs` - `Run()` connects the View and the Model
- `OnTime/Program.cs` - starts the Controller
