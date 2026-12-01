# Cinema booking

Tests for a cinema booking class (C#, NUnit). Task "03.11 Testing cinema booking".

## What is inside

- `MovieTicketBooking.cs` - the first class with its bugs, and two new methods: `CancelBooking` and `GetTotalSales`.
- `MovieTicketBookingTests.cs` - the unit tests.
- `Program.cs` - a program with a menu (book, cancel, price, free seats, sales).

## Bugs we found (we do not fix them, like the task says)

1. No check for an empty movie name.
2. No check for a negative price.
3. `isPremium` is not used in `CalculatePrice`.
4. The price is rounded to 1 digit, not 2.
5. `GetAvailableSeats` does not remove the booked seats.
6. `BookedSeats` is a public list and anyone can change it.

The tests for these 6 bugs **fail on purpose**. This way we can see that the bugs are there.

## What I thought (the task does not say)

- A premium ticket costs more than a normal one (how much is not said).
- The price is rounded to 2 digits, 12.345 becomes 12.35.
- `GetTotalSales` is the number of booked seats * the base price. Cancelled seats do not count.
- Cancel of a wrong seat gives `ArgumentException`. Cancel of a seat that is not booked gives `InvalidOperationException`.

## How to run

```bash
cd "$HOME/Desktop/Developer/училище/Разработка на софтуер/Unit tests/Cinema booking"
dotnet test
dotnet run
```

Test result: 17 pass, 6 fail (the 6 bugs from the first code).
