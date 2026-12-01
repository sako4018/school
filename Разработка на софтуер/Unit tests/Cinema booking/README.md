# Cinema booking

Testing of cinema booking (C#, .NET 10, NUnit). Task "03.11 Testing cinema booking".

## What is inside
- `MovieTicketBooking.cs` - the original class with the bugs left in it and the two new methods `CancelBooking` and `GetTotalSales`.
- `MovieTicketBookingTests.cs` - unit tests (NUnit).
- `Program.cs` - console app with menu (book, cancel, price, free seats, sales).

## Bugs found (not fixed, like the task says. They are shown in the unit tests)
1. No check for empty/null movie name.
2. No check for negative price.
3. `isPremium` is not used in `CalculatePrice`.
4. Price is rounded to 1 digit, not 2.
5. `GetAvailableSeats` does not remove the booked seats.
6. `BookedSeats` is a public list and can be changed from outside.

The tests for these 6 bugs **fail on purpose**. So we can see the bugs are there.

## Things I assumed (the task does not say)
- Premium ticket must cost more than normal one (how much is not defined).
- Price is rounded to 2 digits, 12.345 -> 12.35.
- `GetTotalSales` = number of booked seats x base price. Cancelled seats are not counted.
- Cancel of invalid seat -> `ArgumentException`. Cancel of not booked seat -> `InvalidOperationException`.

## How to run
```bash
cd "Cinema booking"
dotnet test   # tests
dotnet run    # console app
```
Test result: 17 pass, 6 fail (the bugs from the original code).
