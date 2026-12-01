# Iterators - exercise (OOP, 04.05)

Solutions of the 8 tasks from the exercise "Iterators" (school version 04.05 and the original from IT Career).
Every task is a separate console app (`net8.0`).

## How to run

```bash
cd "Task3_ListyIterator"
dotnet run
```

Tasks 3-8 read the input from the console (like in the task). Tasks 1 and 2 have a fixed example in `Main`.

## Tasks

| Folder | Task |
|---|---|
| `Task1_Library` | `Book` and `Library` with `params` |
| `Task2_LibraryIterator` | Own iterator `LibraryIterator` (nested class) |
| `Task3_ListyIterator` | `ListyIterator<T>`: Create, Move, HasNext, Print |
| `Task4_Collection` | `ListyIterator<T>` as `IEnumerable<T>` (`yield return`) and `PrintAll` |
| `Task5_Stack` | Own `Stack<T>` that goes from the top to the bottom |
| `Task6_Frog` | "Frog": `Lake`, even indexes go up, odd indexes go down |
| `Task7_PetClinic` | Pet clinic (extra task) |
| `Task8_LinkedList` | Own linked list `LinkedList<T>` (extra task) |

## Notes

- I follow the school version: `Book.Authors` is `List<string>`, and the cursor of `LibraryIterator` starts from -1.
- In task 7 the command `Create Pet` prints nothing, and the errors are printed as `Invalid Operation!`.
