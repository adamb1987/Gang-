EF Core Migrations — instructions

This project includes `Microsoft.EntityFrameworkCore.Design` and `Microsoft.EntityFrameworkCore.Tools` references.

Local quick commands (host machine):

1. Ensure `dotnet-ef` is installed (global tool):

```bash
dotnet tool install --global dotnet-ef
```

2. Add the initial migration (from workspace root):

```bash
dotnet ef migrations add InitialCreate --project backend/Game.Infrastructure --startup-project backend/GameApi --output-dir Migrations/Initial
```

3. Apply the migration to the database used by `GameApi`'s `POSTGRES_CONN` environment variable:

```bash
# ensure Postgres is running (e.g. docker compose up -d postgres)
dotnet ef database update --project backend/Game.Infrastructure --startup-project backend/GameApi
```

Notes & caveats

- The current domain models use `List<Guid>` for `Operation.CrewIds`. EF Core cannot map collections of primitives as a single column by default. Before scaffolded migrations will compile and work correctly, convert `CrewIds` to a join table or add a value conversion (e.g. JSON string) in `GameDbContext.OnModelCreating`.

- If you prefer to run migrations from inside the running `gameapi` container, you can exec into it and run the same `dotnet ef` commands (ensure the SDK image is used for build/publish if needed).

- Example env for local development when running migration commands:

```bash
export POSTGRES_CONN="Host=localhost;Database=game;Username=game;Password=changeme"
export JWT_SECRET="dev_secret"
```

- If you get errors about model types during `migrations add`, inspect `GameDbContext` mappings — ensure owned types and unsupported collections are configured.

If you want, I can:
- Add a join table entity for `OperationCrew` and update the domain/DbContext accordingly, then scaffold the migration files automatically.
- Or add a JSON conversion for `CrewIds` so EF maps it to a single text column and migrations will succeed.

Tell me which approach you prefer and I'll continue.
