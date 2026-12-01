# Iterators - exercise (OOP, 04.05)

Solutions of the 8 tasks from the exercise "Iterators". Every task is a small separate program.

## How to run

```bash
cd "$HOME/Desktop/Developer/училище/ООП/Iterators-26.11.2026/Task3_ListyIterator"
dotnet run
```

Tasks 3 to 8 read the input from the console. Tasks 1 and 2 have a fixed example in `Main`.

## Tasks

| Folder | Task |
|---|---|
| `Task1_Library` | `Book` and `Library` with `params` |
| `Task2_LibraryIterator` | Own iterator `LibraryIterator` (a class inside a class) |
| `Task3_ListyIterator` | `ListyIterator<T>`: Create, Move, HasNext, Print |
| `Task4_Collection` | `ListyIterator<T>` with `IEnumerable<T>` (`yield return`) and `PrintAll` |
| `Task5_Stack` | Own `Stack<T>` that goes from top to bottom |
| `Task6_Frog` | "Frog": `Lake`, even indexes go first, odd indexes go back |
| `Task7_PetClinic` | Pet clinic (extra task) |
| `Task8_LinkedList` | Own `LinkedList<T>` (extra task) |

## Notes

- `Book.Authors` is `List<string>`. The cursor of `LibraryIterator` starts from -1.
- In task 7 the command `Create Pet` prints nothing. Errors print `Invalid Operation!`.
