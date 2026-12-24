# BoardGameDiary

**BoardGameDiary** is a C# console application for discovering board games and keeping a personal diary of played games. It was developed as a school project to demonstrate object-oriented programming, relational databases, Entity Framework Core, authentication, and CRUD operations.

A visitor can explore the game catalogue without signing in. Registered users can also record games they have played, save their impressions, and manage their own play history.

## Features

| Feature | Guest | Signed-in user |
| --- | :---: | :---: |
| Browse the catalogue | Yes | Yes |
| Search games by title | Yes | Yes |
| Filter by category | Yes | Yes |
| Create an account and sign in | Yes | — |
| Add personal play records | — | Yes |
| List and view personal records | — | Yes |
| Edit and delete personal records | — | Yes |
| Sign out | — | Yes |

The console interface includes a dashboard, colour-coded feedback, masked password input in an interactive terminal, responsive tables, input validation, and confirmation before deleting a record.

## Technology stack

- **C# / .NET 10** — console application and class library
- **Entity Framework Core 10.0.5** — object-relational mapping, LINQ queries and database migrations
- **Microsoft SQL Server** — relational data storage (local development uses SQL Server 2025 in Docker)
- **ASP.NET Core Identity PasswordHasher** — password hashing and verification, without an ASP.NET web application
- **Microsoft.Extensions.Configuration.Json** — reads the connection string from `appsettings.json`
- **JetBrains Rider** — development environment
- **Git and GitHub** — source control

## Solution structure

```text
BoardGameDiary/
├── BoardGameDiary.App/
│   ├── Program.cs
│   ├── StoreDbContextFactory.cs
│   ├── appsettings.json               # Local only; ignored by Git
│   ├── Services/
│   │   ├── AuthService.cs
│   │   ├── GameService.cs
│   │   └── PlayRecordService.cs
│   ├── UI/
│   │   ├── ConsoleMenu.cs
│   │   └── ConsoleUi.cs
│   └── BoardGameDiary.App.csproj
├── BoardGameDiary.Data/
│   ├── Entities/
│   │   ├── User.cs
│   │   ├── GameCategory.cs
│   │   ├── BoardGame.cs
│   │   └── PlayRecord.cs
│   ├── Configurations/
│   │   ├── GameCategoryConfiguration.cs
│   │   └── BoardGameConfiguration.cs
│   ├── Migrations/
│   ├── StoreDbContext.cs
│   └── BoardGameDiary.Data.csproj
├── BoardGameDiary.slnx
├── dotnet-tools.json
├── global.json
└── .gitignore
```

The **App** project handles interaction and business logic. It references **Data**, which defines the entity classes, EF Core context, initial catalogue data and migrations. The Data project does not depend on the console interface.

```mermaid
flowchart LR
    A[Program] --> B[ConsoleMenu]
    B --> UI[ConsoleUi]
    B --> C[Services]
    C --> D[StoreDbContextFactory]
    D --> E[StoreDbContext]
    E --> F[(SQL Server)]
```

## Database design

The database contains four application tables. EF Core also maintains its migration history table.

```mermaid
erDiagram
    GAMECATEGORY ||--o{ BOARDGAME : contains
    BOARDGAME ||--o{ PLAYRECORD : appears_in
    USER ||--o{ PLAYRECORD : owns
    GAMECATEGORY {
        int Id PK
        string Name
    }
    BOARDGAME {
        int Id PK
        string Title
        string Description
        int GameCategoryId FK
    }
    USER {
        int Id PK
        string Username UK
        string PasswordHash
    }
    PLAYRECORD {
        int Id PK
        int UserId FK
        int BoardGameId FK
        date PlayedOn
        string Impressions
    }
```

- **GameCategory:** one category can contain many games.
- **BoardGame:** each game belongs to one category and can appear in many play records.
- **User:** each account has a unique username, a stored password hash and its own records.
- **PlayRecord:** each entry belongs to exactly one user and one board game.

### Initial catalogue

The initial migration inserts three categories and ten board games using EF Core seed configurations.

| Category | Games |
| --- | --- |
| Strategy | Chess, Catan, Risk |
| Family | Monopoly, Carcassonne, Ticket to Ride, Azul |
| Party | Codenames, Dixit, Dobble |

No user accounts or play records are seeded.

## Getting started

### Prerequisites

- .NET 10 SDK (check with `dotnet --version`)
- A running Microsoft SQL Server instance
- Docker Desktop if using the local development container
- Rider or any editor with a terminal

### 1. Clone the repository

```bash
git clone https://github.com/BerkManolov27/BoardGameDiary.git
cd BoardGameDiary
```

All commands below are run from the **solution root**, where `BoardGameDiary.slnx` is located.

### 2. Start SQL Server

For the existing local Docker container:

```bash
docker start School_DB
docker ps
```

If `School_DB` is already running, only `docker ps` is necessary. Verify that SQL Server is ready and the configured host port (normally 1433) is available. If using a different SQL Server installation, use its actual host, port and credentials in the next step.

### 3. Configure the local connection string

Create **`BoardGameDiary.App/appsettings.json`**:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=127.0.0.1,1433;Database=BoardGameDiary;User Id=sa;Password=YOUR_SQL_SERVER_PASSWORD;TrustServerCertificate=True;"
  }
}
```

Replace the placeholder with your own SQL Server password and use the database name intended for this project. The project copies the file into the build output folder. Do **not** commit real credentials; the local configuration file is excluded by `.gitignore`. The certificate-trust setting is intended for local development; production environments should use properly validated certificates and protected secrets.

### 4. Restore the dependencies and local EF Core tool

```bash
dotnet restore
dotnet tool restore
```

The repository pins the local `dotnet-ef` tool to version 10.0.5, matching EF Core.

### 5. Apply the existing database migration

```bash
dotnet tool run dotnet-ef database update \
  --project BoardGameDiary.Data \
  --startup-project BoardGameDiary.App \
  --context StoreDbContext
```

This applies the existing `InitialCreate` migration and fills the catalogue. It does not create another migration.

### 6. Build and run

```bash
dotnet build
dotnet run --project BoardGameDiary.App
```

Alternatively, open the solution in Rider and select the **BoardGameDiary.App** run configuration. If you are already in the App project folder, use `dotnet run` instead.

## Using the application

| Option | Action |
| ---: | --- |
| 1 | Create an account (guest) |
| 2 | Sign in (guest) |
| 3 | Sign out (signed in) |
| 4 | Browse all games |
| 5 | Search by title |
| 6 | Browse by category |
| 7 | Add a play record (signed in) |
| 8 | View play history (signed in) |
| 9 | View record details (signed in) |
| 10 | Edit a record (signed in) |
| 11 | Delete a record (signed in) |
| 0 | Exit |

For a new play record, select a game ID from the catalogue, enter the date in `yyyy-MM-dd` format (or accept today's default), and write your impressions. The game and current user are linked through foreign keys. Edit allows the date and impressions to change. To delete a record, type `YES` when prompted.

## Validation and access control

- Usernames are required, trimmed, limited to 50 characters and unique.
- Passwords must contain at least eight characters and match the confirmation on registration.
- Passwords are stored as salted hashes using `PasswordHasher<User>`, not as plaintext.
- Registration does not automatically sign the user in. Sign-in sets the current user ID and username in memory; sign-out clears them.
- Game IDs must exist. Play dates must be valid and cannot be in the future. Impressions must contain 1–1,000 characters after trimming.
- Personal diary methods check the authenticated user. Record lookup, editing and deletion match both the record ID and current user ID.
- Database constraints provide an additional layer of integrity: required columns, maximum lengths, primary keys, foreign keys and a unique username index.

## Manual verification

After setup, try these checks in a disposable local database:

- Browse all ten seeded games as a guest; search for `Chess` and filter by Strategy.
- Register a new account, test a duplicate username and an incorrect password, then sign in correctly.
- Add a record, open it, edit its impressions and confirm the revised value appears.
- Sign out, create a second account, and try to open or edit the first account's record ID. Access should be denied.
- Sign back into the first account, cancel deletion once, then confirm it. Verify the record disappears.
- Restart the program and sign in again to check that saved data persists while session state resets.

## Troubleshooting

| Problem | What to check |
| --- | --- |
| SQL Server connection fails | Start Docker/SQL Server, verify the host and port, then check credentials. |
| Connection string not found | Check `BoardGameDiary.App/appsettings.json` and the `DefaultConnection` key. |
| No tables or seeded games | Apply the existing migration with the command above. |
| Project path does not exist | Run root commands from the solution root, or use `dotnet run` inside the App folder. |
| EF tool version mismatch | Restore and use the repository's local `dotnet-ef` tool. |

## Author

**Berk B. Manolov** And **Codex** — school C# / database project.

Repository: [BerkManolov27/BoardGameDiary](https://github.com/BerkManolov27/BoardGameDiary)
