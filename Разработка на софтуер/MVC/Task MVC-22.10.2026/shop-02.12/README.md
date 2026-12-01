# Shop

Small MVC program for the task "Shop" (shop-02.12).

The program reads the product, the city and the quantity (each on a new line). It shows the price: price of one * quantity.

| City | coffee | water | juice | sweets | peanuts |
| --- | --- | --- | --- | --- | --- |
| Sofia | 0.50 | 0.80 | 1.20 | 1.45 | 1.60 |
| Plovdiv | 0.40 | 0.70 | 1.15 | 1.30 | 1.50 |
| Varna | 0.45 | 0.70 | 1.10 | 1.35 | 1.55 |

If the product or the city is unknown, or the quantity is negative, it shows `Wrong input!`.

## How to run

```bash
cd "$HOME/Desktop/Developer/училище/Разработка на софтуер/MVC/Task MVC-22.10.2026/shop-02.12/Shop"
dotnet run
```

## Example

| Input | Output |
| --- | --- |
| coffee, Varna, 2 | 0.9 |
| peanuts, Plovdiv, 1 | 1.5 |
| juice, Sofia, 6 | 7.2 |
| water, Plovdiv, 3 | 2.1 |
| sweets, Sofia, 2.23 | 3.2335 |
| tea, Sofia, 2 | Wrong input! |

## Files

- `Shop/Models/Model.cs` - data, check (`IsValid`), prices (`Prices`) and calculation (`Calculate`)
- `Shop/Views/View.cs` - reads from the console (`GetValues`) and shows the result (`ShowVal`, `ShowError`)
- `Shop/Controllers/Controller.cs` - `Run()` connects the View and the Model
- `Shop/Program.cs` - starts the Controller
