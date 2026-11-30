# Blackhood

A medieval murder mystery in the browser. Up to 20 people are snowed in in a village — and **one of them is a killer**. Every night someone dies; every evening, before bed, the village votes who the killer is and hangs someone. Everyone has a secret role, the dead never reveal theirs, and one of five hosts tells the story. Singleplayer against NPC villagers is playable; multiplayer is in the menu but not built yet.

📜 **Rules and documentation**
- Rules: [RULES.md](docs/RULES.md) · Word: [English](docs/Blackhood-Concept-and-Rules-EN.docx) · [Български](docs/Blackhood-Concept-and-Rules-BG.docx)
- Project documentation: [DOCUMENTATION.md](docs/DOCUMENTATION.md) · Word: [English](docs/Blackhood-Documentation-EN.docx)
- Design ideas behind this version: [English](docs/Blackhood-Ideas-Town-Host-Roles-EN.docx) · [Български](docs/Blackhood-Ideas-Town-Host-Roles-BG.docx)

> The earlier inn version (the tavern games Gifts and Bones) is kept on the local branch `inn-prototype`.

## The game in short

- **8, 12, 16 or 20 people.** The Killer, the Confessor, the Healer and the Hunter are always there; the other roles are drawn at random (Watchman, Beggar, Tracker, Innkeeper, Witness, Herbalist, Knight, Blacksmith, Mayor, Judge, Bellringer, Apprentice, Twins, Matchmaker, Elder, Monk, Gravedigger…).
- **Night** — the killer murders; the night roles act. **Morning** — the host announces the dead (never their role), sometimes a clue about the killer's looks, sometimes an event. **Day** — accuse, defend, claim a role, reveal a confession, say what you saw. **Evening** — vote: who is the killer?
- The village wins when the killer dies. The killer wins when only two are left — or when the thaw opens the pass.
- Every game: a different host (the Reeve, the Gravedigger, the Abbess, the Jester-King, the Witchfinder) and a different killer manner (Strangler, Poisoner, Butcher, Shadow, Preacher, Framer).

## Layout

| Folder | What it is | Opened with |
|---|---|---|
| `Blackhood.sln` | The C# solution | **Visual Studio** |
| `src/Blackhood.Engine` | Pure game logic — `Village/` holds the rules, hosts, NPC AI and per-seat view | |
| `src/Blackhood.Data` | EF Core **code-first**: users, matches, logs, characters; migrations in `Migrations/` | |
| `src/Blackhood.Api` | ASP.NET Core API: auth, village (`/api/village`), logs, character admin | |
| `tests/Blackhood.Engine.Tests` | xUnit: rules, a scripted human for every role and host, AI-vs-AI balance | |
| `client/` | React + Vite + TypeScript: menu, arrival, village screen, admin editor | **VS Code** |
| `content/characters/` | Written characters as JSON (seed an empty database) | |
| `tools/` | Docs generator (`node tools/word-docs/build.js`), one-click launcher, content tools | |

## One-click start (for testing)

- **Double-click `Start Blackhood.cmd`** (or the **Blackhood** desktop shortcut): starts the API and the client in two minimised windows, waits for them and opens the game. If the API is already running from Visual Studio, it uses that.
- **`Stop Blackhood.cmd`** (or **Stop Blackhood** on the desktop) stops both.
- Recreate the shortcuts with `tools/run/create-shortcuts.ps1`.

## Manual start

**1. API** — in Visual Studio: startup project `Blackhood.Api`, profile **http**, F5. Or:

```powershell
dotnet run --project src/Blackhood.Api --launch-profile http
```

The API listens on `http://localhost:5125`. In Development, on start it:
- applies migrations to SQL Server LocalDB `(localdb)\MSSQLLocalDB`, database `Blackhood`
- imports characters from `content/characters/` that are not in the database yet
- grants the Admin role to the users in `Admin:Users`

**2. Client** — in a separate terminal (or VS Code's terminal):

```powershell
cd client
npm install
npm run dev
```

Open `http://localhost:5173`. Vite proxies `/api` to the API, so the login cookie works without CORS.

## Tests

```powershell
dotnet test
```

The balance simulation plays 500 NPC-only villages per size; the killer wins about 39–45% of them.

## New migration (code-first)

After changing the entities (`src/Blackhood.Data`):

```powershell
dotnet ef migrations add NameOfTheChange -p src/Blackhood.Data -s src/Blackhood.Api
```

The database updates itself the next time the API starts.

## Troubleshooting

**`Cannot create file 'C:\Users\<you>\Blackhood.mdf' because it already exists`** when the API starts.
The LocalDB instance has "forgotten" the database but its files are still on disk. Re-attach them (data is kept):

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -Q "CREATE DATABASE [Blackhood] ON (FILENAME = N'$env:USERPROFILE\Blackhood.mdf'), (FILENAME = N'$env:USERPROFILE\Blackhood_log.ldf') FOR ATTACH;"
```

If you don't need the data, delete `Blackhood.mdf` and `Blackhood_log.ldf` from `%USERPROFILE%` — the API recreates the database and imports the characters.

## Test accounts (local only)

| Name | E-mail | Password | Role |
|---|---|---|---|
| `tester` | `tester@blackhood.test` | `candlelight42` | Admin |
| `quick` | `quick@blackhood.test` | `1` | — |

In Development registration accepts any password (even "1").

## Game logs

Every village writes its play-by-play to the `GameLogs` table: roles, host, killer manner and looks at the start, each move, the public events, the private night findings and the result. Admins read them at `GET /api/admin/logs` and `GET /api/admin/logs/{matchId}`. Admins also see a **Characters** link in the menu → `/admin`.
