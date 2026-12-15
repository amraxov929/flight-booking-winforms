# Flight Booking (WinForms)

A small flight ticket booking app written in C# with Windows Forms (.NET 8). It was a course assignment; the user interface is in Turkish.

## What it does

1. **Route selection:** routes are read from `routes.txt` (one `From,To,Price` per line). Choosing a departure city lists only the destinations that have a route from it.
2. **Passengers and date:** 1–2 passengers; past dates cannot be selected.
3. **Booking options:**
   - seat selection (seats 1A–3B; two passengers cannot take the same seat),
   - class: Economy, or Business (ticket price × 2),
   - extras: extra baggage (+800), meal (+500), flexible change (+1000), flexible cancellation (+1000).
4. **Summary:** route, date, seats, class, extras and the total price.

The total is recalculated from the current choices every time something changes, so toggling options in any order always gives the same result. The price box is read-only.

## Running

Requires Windows and the .NET 8 SDK.

```powershell
dotnet run --project src
```

`routes.txt` is copied next to the executable and loaded automatically. If it is missing, the app asks for a route file; invalid lines are skipped.

## Project layout

| File | Purpose |
|---|---|
| `src/Rota.cs` | Route record and the route file parser |
| `src/FiyatHesaplayici.cs` | Price calculation (class multiplier and extras) |
| `src/Form1.cs` | Route, passenger and date selection |
| `src/Form2.cs` | Seats, class, extras and the booking summary |
| `src/routes.txt` | Sample routes |

## Changes from the original assignment

- The price is taken from the selected route pair. Before, it came from the departure list only, so unrelated city pairs could be booked at the wrong price.
- Business and the extras are calculated from scratch. Before, Business doubled the running total including extras, so toggling options gave wrong totals.
- The price box can no longer be edited by hand.
- Flexible cancellation now has a fee like the other extras.
- Seat selection checks for duplicate and missing seats and turns off cleanly.
- Past dates are blocked, and the passenger limit applies from the start.
- The route file is loaded automatically, and invalid lines are skipped.
- Unused fields and empty event handlers were removed, and the UI text spelling was fixed.

## License

MIT
