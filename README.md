# Event Registration API

A REST API for campus events. Students can register for an event, & the API stops duplicates, full events & events that already happened.

Built with ASP.NET Core Web API (.NET 9) & Entity Framework Core as a Sheridan College course project.

## Endpoints

| Method | Address | What it does |
| :--- | :--- | :--- |
| `GET` | `/api/events` | Lists events by date, with spots left |
| `GET` | `/api/events/{id}` | Shows one event |
| `POST` | `/api/events` | Creates an event |
| `GET` | `/api/events/{id}/registrations` | Lists who registered |
| `POST` | `/api/events/{id}/registrations` | Registers a student |
| `DELETE` | `/api/registrations/{id}` | Cancels a registration |

## Rules

- Events need a future date & a capacity from 1 to 500
- One registration per email for each event (`409` if repeated)
- Full events return `409`, & past events return `400`

## Run it

You need the [.NET 9 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run
```

Then open http://localhost:5126/swagger to try every endpoint in the browser.

On macOS & Linux it uses the SQLite file in this repo. On Windows it looks for SQL Server LocalDB, but the database setup was made for SQLite. To use the included file there too, change `UseSqlServer` to `UseSqlite` & `DefaultConnection` to `SqliteConnection` in `Program.cs`.

## Where things are

| Folder | What it holds |
| :--- | :--- |
| `Controllers/` | Endpoints |
| `Services/` | Registration rules & database work |
| `DTOs/` | What goes in & out of the API |
| `Validation/` | The future date check |
| `Models/`, `Data/`, `Migrations/` | Database |
