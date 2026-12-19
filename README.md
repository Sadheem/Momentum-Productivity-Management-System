# Momentum — personal productivity system

Three-tier ASP.NET Web Forms solution targeting .NET Framework 4.8 and SQL Server. The projects are `Momentum.Web` (presentation), `Momentum.BLL` (validation and application rules), and `Momentum.DAL` (ADO.NET repositories). It is built against the supplied `MomentumDB` schema and does not contain a database creation or migration script.

## Setup

1. Open `Momentum.sln` in Visual Studio with the .NET Framework 4.8 Developer Pack and ASP.NET/Web Forms project support installed.
2. Confirm SQL Server Express is running and that the existing database is named `MomentumDB` on `localhost\SQLEXPRESS`.
3. In `Momentum.Web\Web.config`, change the `MomentumDB` connection string to match the Windows account or SQL login used by the application. The supplied setting uses Windows Integrated Security. Do not commit production credentials.
4. Grant that SQL principal only the database permissions required by the application. No setup SQL is run by the application.
5. Set `Momentum.Web` as the startup project and run under IIS Express. Bootstrap and Chart.js are loaded from jsDelivr, so the browser needs access to that CDN.
6. Create a new account in the application. Passwords for new accounts are stored as salted PBKDF2 hashes.

The default connection string is configured for local development and does not enable HTTPS. Deploy behind HTTPS before using credentials outside a local development environment. ASP.NET session authentication is used; production deployment should add HTTPS-only cookies, anti-CSRF protection, and a hardened secret/configuration process.

## Implemented in this version

- Registration, login and logout with PBKDF2 password hashing and per-user session checks.
- Dashboard summaries; task create, list, complete and cancel; task due dates, priority and notes.
- Separate habit create/list and date-keyed check-ins. The unique `(HabitId, ProgressDate)` constraint and transaction prevent repeat completion. Task and habit check-ins issue one XP transaction per qualifying event.
- Goals and milestones, milestone completion, progress counts, and one-time milestone XP.
- Daily journal upsert and history, using the existing unique user/date constraint.
- Due-date calendar list, seven-day task/habit activity chart, XP/level summary, unlocked achievement list, and saved theme/notification preference settings.
- Responsive Bootstrap layout and light/dark/system appearance selection.
- Parameterized SQL, user ownership predicates, and transactional registration, task completion, habit completion, and milestone completion.

## Limitations and known gaps

- Live SQL Server validation could not be completed in this session: `localhost\SQLEXPRESS` returned “Error Locating Server/Instance Specified.” The schema inventory is from the supplied SQL file. Verify against the live database before deployment.
- This iteration does not implement task/habit editing, task/habit comments or attachments, recurring task generation, selected weekday schedules, reminder dispatch, in-app notifications, browser push/VAPID subscriptions, user profile editing, timezone configuration, advanced recovery/streak calculations, monthly productivity scoring, goal links to tasks/habits, or automatic achievement unlocking. These features are not represented as complete.
- The existing `DailyReflections` table has one reflection text column, so the UI keeps the three reflection prompts together in one text field. It has no separate columns for “went well,” “challenges,” and “tomorrow.”
- Recurrence series and recurrence weekdays exist, but `Tasks` has no series/occurrence reference. Independent recurring occurrences cannot be reliably tied back to a series without an additive schema change.
- `UserSettings` has theme and notification flags but no timezone or daily reminder time. The current date handling uses the web server’s local date.
- Existing password hash formats were not specified in the schema. Login verifies the PBKDF2 format created by this application; compatibility with existing accounts must be confirmed before public registration/login is enabled.
- The browser notification preference is stored, but no push service or background scheduler is included. No schema migration is proposed or executed.
- Existing tables and records were not modified by this work. No database script is executed on application startup.

## Verification performed

- MSBuild compiled the DAL, BLL and Web C# projects successfully for Debug / .NET Framework 4.8.
- Runtime registration/login, CRUD, ownership isolation, database connectivity, and preservation of live database rows were not integration-tested because the SQL Server instance was unreachable.
- Review `Database/Schema-Compatibility.md` for the inspected tables, columns, constraints and foreign keys.

## Interface refresh

The shared master page now provides a responsive navigation shell, inline accessible SVG icons, active navigation states, and light/dark/system themes. Login and registration use labeled fields, inline validation, and password visibility controls. Dashboard, tasks, habits, calendar, goals, analytics, journal, achievements, and settings share the same cards, forms, typography, spacing, and responsive layout. Web Forms validators use the framework's built-in behavior without a jQuery dependency.

The interface was checked with ASP.NET page precompilation. Browser-level, database-backed page flows remain limited by the unavailable local SQL Server instance.

## Restored shared interface

The shared master page and stylesheet have been restored from `Backup1`. The sidebar uses inline SVG icons with explicit dimensions. Login and registration retain the current labeled fields, validators, password visibility controls, and authentication code. CSS and JavaScript URLs resolve from the application root and include a version token to avoid stale cached assets. Only the shared master, CSS and JavaScript files were changed; presentation page markup and all BLL/DAL/database files were preserved.

Verification after restoration: Visual Studio MSBuild Debug and Release rebuilds succeeded for Momentum.DAL, Momentum.BLL and Momentum.Web. ASP.NET precompilation of the full Web Forms site succeeded. A live desktop browser layout check could not be completed in this environment, so visual rendering should be confirmed after opening the restored solution in Visual Studio.

## Registration theme constraint fix

Registration now inserts `Dark` into `UserSettings`, matching the existing `CK_UserSettings_Theme` constraint. The Settings dropdown permits only `Dark` and `Light`; the BLL normalizes case and rejects all other values, and the DAL independently enforces the same whitelist before updates. The existing serializable SQL transaction includes both the `Users` and `UserSettings` inserts and rolls back on failure. No schema or SQL migration was made.

A read-only orphan count query was attempted but could not connect because `localhost\SQLEXPRESS` is not available in this environment (SQL error 26). Historical orphan counts therefore remain unverified. The registration transaction prevents a failed settings insert from leaving the corresponding new user row committed.

Verification: Debug and Release rebuilds succeeded for Momentum.DAL, Momentum.BLL and Momentum.Web; ASP.NET precompilation succeeded. `NormalizeTheme` returned canonical `Light`/`Dark` for valid inputs and rejected `System`. A live registration/database integration test requires the SQL Server instance.

## UI improvement phases

Phase 1 updates only the shared presentation shell: design tokens, common links/forms/buttons/cards/tables, SVG icon sizing, accessible responsive navigation, and light/dark/system appearance handling. Dashboard and feature page markup are intentionally unchanged pending review of this shared layer.

Phase 1 verification: Debug and Release builds passed for the DAL, BLL, and Web projects; ASP.NET precompilation succeeded; Node syntax validation passed; the precompiled site contains the shared CSS and JavaScript assets.

## Dashboard refinement

The dashboard statistics now use compact semantic SVG icons and stronger number hierarchy. The daily progress track uses a muted theme-aware track and purple fill with a dynamically updated accessible percentage. The dashboard task column is wider, vertical header spacing is reduced, and empty states for tasks, habits, deadlines, goals and recent completions include concise guidance and relevant actions. No dashboard queries or BLL/DAL code were changed.

Verification: Debug and Release builds passed for all three projects; ASP.NET site precompilation succeeded. Database-backed visual data was not integration-tested because the local SQL Server instance is unavailable.
