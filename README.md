# Web Forms to Blazor: a side-by-side migration

[![CI](https://github.com/dgrabowski-dev/webforms-to-blazor-migration/actions/workflows/ci.yml/badge.svg)](https://github.com/dgrabowski-dev/webforms-to-blazor-migration/actions/workflows/ci.yml)

This is my working example of moving a live ASP.NET Web Forms app to .NET 10 Blazor **one module at a time**, with both
apps running against the same SQL Server database and no downtime.

The domain is a made-up gym, and I wrote all the code and data from scratch for this repository.

## Why I built this

Most companies with a .NET history still run Web Forms somewhere, and Web Forms has no upgrade path to modern
.NET. A full rewrite freezes feature work for months and puts all the risk on one switch-over day. I wanted to
show the alternative working end to end, along with the parts that make it safe:

- **Two apps, one database.** The modern app maps the legacy tables but never migrates them. Its own tables
  live in a separate schema.
- **A cutover switch with instant rollback.** A table both apps read decides who serves each module. Moving a
  module, or moving it back, is a data change rather than a deployment.
- **Parity tests against the legacy code.** Integration tests call the old stored procedures and the new EF Core
  code on a real SQL Server, and fail if they disagree.
- **Known legacy defects fixed by design,** not patched (see [below](#legacy-defects-kept-on-purpose)).

## Architecture

```mermaid
flowchart LR
    user((Staff))
    subgraph legacy["Legacy app · .NET Framework 4.8"]
        wf["Web Forms pages<br/>ADO.NET + stored procedures"]
    end
    subgraph modern["Modern app · .NET 10"]
        bz["Blazor Server UI"]
        core["Core<br/>business rules"]
        infra["Infrastructure<br/>EF Core"]
        bz --> core --> infra
    end
    subgraph db["SQL Server · one database"]
        dbo[("dbo schema<br/>Members, Classes, Bookings<br/>owned by legacy scripts")]
        app[("app schema<br/>ModuleCutover, AuditEntries<br/>owned by EF Core migrations")]
    end

    user --> wf
    user --> bz
    wf -- "links / redirects for<br/>migrated modules" --> bz
    bz -- "links for modules<br/>not yet migrated" --> wf
    wf --> dbo
    wf -. "reads cutover switch" .-> app
    infra --> dbo
    infra --> app
```

## Migration status

| Module | Served by | Notes |
|--------|-----------|-------|
| Members | Modern app, ready for cutover | Search, add, edit, change history |
| Classes and bookings | Legacy | Next to move |

## Running it

### Option 1: modern app and database (any OS, Docker)

```bash
cp .env.example .env        # then set MSSQL_SA_PASSWORD
docker compose up --build
```

Open http://localhost:8080. Compose creates the legacy schema and sample data from `database/legacy`, then the
modern app applies its migrations on start-up.

### Option 2: both apps side by side (Windows, Visual Studio 2022 or later)

1. Start the database: `docker compose up sqlserver db-init`
2. Legacy app: copy `legacy/RiversideGym.Legacy/connectionStrings.example.config` to `connectionStrings.config`
   (git-ignored) and set the password.
3. Modern app: store the connection string in user secrets, so it is never committed:
   ```bash
   dotnet user-secrets --project src/RiversideGym.Web set ConnectionStrings:Gym "Server=localhost,1433;Database=RiversideGym;User Id=sa;Password=<your password>;TrustServerCertificate=True"
   ```
4. Open `RiversideGym.slnx`, set both `RiversideGym.Legacy` and `RiversideGym.Web` as startup projects, and run.
   The legacy app runs on https://localhost:44380 (IIS Express) and the modern app on https://localhost:7180.

### Try a cutover

1. In the legacy app, open **Members**. It is served by Web Forms.
2. In the modern app, open **Migration status** and choose **Move to modern** for `members`.
3. Within 30 seconds, the legacy app's **Members** link and any old bookmarks to `Members.aspx` go to the modern app.
4. Choose **Roll back to legacy** and it returns, with no deployment either way.

## Project layout

```
database/legacy/            Legacy schema, stored procedures and sample data (SQL scripts, as the old app had)
legacy/RiversideGym.Legacy  The Web Forms app (.NET Framework 4.8, ADO.NET)
src/RiversideGym.Core       Domain and business rules, no framework dependencies
src/RiversideGym.Infrastructure  EF Core mapping and migrations
src/RiversideGym.Web        Blazor Server app
tests/                      Unit tests and integration tests
```

## Testing

| Level | What it proves | Runs against |
|-------|----------------|--------------|
| Unit (`RiversideGym.Core.Tests`) | Business rules: validation, normalisation, duplicate emails, audit entries, cutover rules | In-memory fakes |
| Integration (`RiversideGym.IntegrationTests`) | Migrations stay out of `dbo`; the model matches the migrations; the modern code reads and writes `dbo.Members` exactly as the legacy procedures do | Real SQL Server in Docker (Testcontainers), built from the legacy scripts and then migrated |

I haven't tested the Blazor components or the legacy pages themselves yet. I put the effort into the parity tests,
which cover the data contract between the apps, because that's where a side-by-side migration usually breaks.

```bash
dotnet test --project tests/RiversideGym.Core.Tests
dotnet test --project tests/RiversideGym.IntegrationTests   # needs Docker running
```

CI runs formatting checks, the build, both test suites and a vulnerable-package scan on every push. It also
builds the legacy app on Windows, and publishes the idempotent SQL script for the `app` schema as an artifact.
On a shared production database, I'd apply schema changes as a reviewed script, not by the app at start-up.

## Legacy defects kept on purpose

I gave the legacy app two common Web Forms problems on purpose, so the migration can show how they get fixed.

- **Session state shared between tabs.** `MemberEdit.aspx` keeps the id of the member being edited in
  `Session`, which every tab shares. Open two members in two tabs, save the first, and the second member is
  silently overwritten. The modern app takes the id from the route (`/members/{id}`), so each tab has its own state.
- **Overbooking race.** `usp_Booking_Create` checks capacity and inserts in two steps, so two simultaneous
  bookings can overfill a class. It is scheduled for fixing when the Classes module moves.

## Known limitations

- **No sign-in yet.** Changes are audited as `unauthenticated`, and the Migration status page is open to
  anyone. Sharing sign-in across both apps is the next thing I'd design.
- **A save and its audit entry are written in two transactions.** If the audit write fails, the change is kept
  without its history. My fix would be to write both through one `DbContext` and transaction.
- **Last write wins** when the same member is edited in both apps at once, because a concurrency column can't be
  added to a legacy table without changing the legacy app.
- **Cutover takes up to 30 seconds** to reach the legacy app, because of its cache.
- **Classes and bookings** aren't migrated yet; that's the next module I'll move.

## What I would change at larger scale

- Put a reverse proxy (YARP) in front, so users see one URL space.
- Move the cutover switch to a feature-flag service with per-user targeting, so a module can be rolled out to
  one team first.
- Replace the legacy cache read with a change notification, so cutover is instant.

## Built with

.NET 10 · Blazor Server · EF Core 10 · SQL Server 2022 · xUnit v3 · Testcontainers · GitHub Actions · Docker ·
ASP.NET Web Forms on .NET Framework 4.8 (legacy side)
