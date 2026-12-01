# Aim Tracker

A Duolingo style practice tracker for Aimlabs, built on Orchard Core CMS (ASP.NET Core, net8.0).
It is not an AI coach. You log minutes per exercise, keep a daily streak, and a weekly recap shows
what you practiced, what is still missing before Sunday 23:59, and how your optional Voltaic rank
score changed compared with last week.

## Run it

1. Install the .NET 8 SDK.
2. From the repository root: `dotnet build` and then `dotnet run --project src/AimTracker.Web`.
3. Open the shown address and run the Orchard setup. Choose the recipe "Aim Tracker".
4. Sign in and open Quick log (`/aim/log`). Use "Add demo data" on `/aim/recap` to fill the recap.

## Structure

| Path | Content |
| --- | --- |
| `src/AimTracker.Web` | Web host (Program.cs with AddOrchardCms and UseOrchardCore) |
| `src/Modules/AimTracker` | The custom module |
| `src/Themes/DarkAimTheme` | The custom theme |

## Features

* Quick log: one tap per exercise and block of minutes, no whole routine tracking.
* Streak: a day counts when the daily minimum (default 30 min) is reached.
* Reminder banner on every front end page while today's minimum is missing.
* Login greeting with streak and minutes left.
* Weekly checklist per technique (clicking, tracking, switching) with targets, per exercise totals,
  exercises not practiced, most practiced exercise.
* Optional Voltaic rank score per session with the change against the previous week.
* Goals are editable in the admin under Settings, Aim Tracker.
* JSON API: `GET /api/aim/today` and `GET /api/aim/week?offset=-1`.

## Where the course requirements live

| Requirement | File |
| --- | --- |
| Custom content part | `Models/AimSessionPart.cs` |
| Content type | `Migrations.cs` (TrainingSession and two widget types) |
| Display drivers | `Drivers/AimSessionPartDisplayDriver.cs`, `Drivers/AimWidgetDisplayDrivers.cs` |
| Handler | `Handlers/AimSessionPartHandler.cs` |
| Index (YesSql map index) | `Indexes/AimSessionPartIndex.cs` |
| Migrations | `Migrations.cs` |
| Widgets | `AimTodayWidget`, `AimWeekWidget` (see recipe and drivers) |
| Settings | `Settings/AimSettings.cs`, `Settings/AimSettingsDisplayDriver.cs` |
| Permission, admin menu | `AimPermissions.cs`, `AdminMenu.cs` |
| Background task | `Services/AimStreakBackgroundTask.cs` |
| Event handler | `Events/LoginGreeting.cs` |
| Filter | `Filters/ShapeInjectionFilter.cs` |
| Controllers, API | `Controllers/` |
| Caching | `Services/AimStatsService.cs` (IMemoryCache) |
| Recipe | `Recipes/aimtracker.recipe.json` |
| Custom theme | `src/Themes/DarkAimTheme` |

## Notes

* Data is stored in `App_Data`, which is not committed.
* The Voltaic score is entered by hand because Voltaic has no public API.
