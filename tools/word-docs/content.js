// Project documentation (English). Blocks: h1, h2, p, note, ul, ol, table.
// Inline: **bold**, *italic*, `code`. Also exported to docs/DOCUMENTATION.md.

const date = '30 Nov 2026'

const docsEn = {
  title: 'Blackhood',
  subtitle: `Project documentation · v2.0 — one killer · ${date}`,
  header: 'Blackhood — documentation',
  blocks: [
    { t: 'h1', v: '1. Overview' },
    { t: 'p', v: 'Blackhood is a browser game: a medieval murder mystery in a snowed-in village of 8 to 20 people with **one killer** among them. Every night the killer murders someone; every evening the village votes who the killer is and hangs one person. Everyone has a secret role, the dead never reveal theirs, and one of five hosts tells the story. Singleplayer is playable; multiplayer is present in the menu but not built yet. The full rules are in *Blackhood-Concept-and-Rules* (Word, English and Bulgarian) and in `docs/RULES.md`.' },
    { t: 'p', v: 'The game itself — interface, hosts, villagers — is in **English**.' },
    { t: 'table', head: ['Layer', 'Technology', 'Opened with'], widths: [2, 5, 2], rows: [
      ['Game logic', 'C# class library `Blackhood.Engine`, .NET 10', 'Visual Studio'],
      ['Data', 'EF Core 10 code-first, SQL Server LocalDB', 'Visual Studio'],
      ['API', 'ASP.NET Core minimal APIs, Identity (cookie)', 'Visual Studio'],
      ['Client', 'React 19 + Vite + TypeScript', 'VS Code'],
      ['Tests', 'xUnit `Blackhood.Engine.Tests` (rules + AI simulation)', 'Visual Studio'],
      ['Content', 'Characters as JSON in `content/characters/`, portraits in `content/portraits/`', 'Admin editor'],
    ] },
    { t: 'note', v: 'The server is authoritative: the full match state never leaves it. The client receives only what the player may see — never another living or dead person\'s role until the game is over.' },

    { t: 'h1', v: '2. Repository layout' },
    { t: 'table', head: ['Folder', 'Contents'], widths: [3, 7], rows: [
      ['`src/Blackhood.Engine/Village`', '`State.cs` (roles, manners, hosts, events, match state), `VillageRules.cs` (sizes, deck, thaw, role texts), `Hosts.cs` (the five hosts, looks and clues, generated townsfolk), `VillageGame.cs` (the night/day loop and every rule), `VillageAi.cs` (NPC minds), `VillageView.cs` (what one seat sees).'],
      ['`src/Blackhood.Engine`', '`Characters.cs` (traits and tells the AI reads), `Rng.cs` (deterministic, saveable random generator).'],
      ['`src/Blackhood.Data`', 'DbContext, entities, migrations, the character model, validator and JSON import/export.'],
      ['`src/Blackhood.Api`', 'Endpoints: auth, village, characters, admin, game logs; startup migration and seeding.'],
      ['`tests/Blackhood.Engine.Tests`', 'Rule tests, a scripted human for every role and host, and AI-vs-AI balance simulation.'],
      ['`client/`', 'Main menu, the arrival, the village screen, the admin character editor.'],
      ['`content/`', 'Written characters as JSON (P01–P13 play as villagers).'],
      ['`tools/`', 'Word/Markdown documentation generator (`word-docs`), one-click launcher (`run`), content tools.'],
      ['`docs/`', 'Rules and documentation (Word and Markdown), design idea documents.'],
    ] },

    { t: 'h1', v: '3. Running it' },
    { t: 'ol', v: [
      '**One click** — the desktop shortcut **Blackhood** (or `Start Blackhood.cmd`) starts the API and the client in minimised windows and opens http://localhost:5173. **Stop Blackhood** closes them. Shortcuts are recreated with `tools/run/create-shortcuts.ps1`.',
      '**Visual Studio** — `Blackhood.Api` is the startup project; choose the **http** profile and press F5. In Development it migrates the LocalDB database, imports missing characters and grants the Admin role to the configured users.',
      '**VS Code** — `cd client`, `npm install`, `npm run dev`. Vite proxies `/api` to http://localhost:5125.',
      '**Test accounts** (local only): `tester` / `candlelight42` (Admin), `quick` / `1`. In Development any password is accepted at registration.',
      '**Tests** — Test Explorer in Visual Studio, or `dotnet test`.',
      '**Docs** — `node tools/word-docs/build.js` rebuilds the Word files and `docs/*.md`.',
    ] },

    { t: 'h1', v: '4. The player\'s journey' },
    { t: 'h2', v: 'Main menu' },
    { t: 'ul', v: [
      'Night sky, moon, falling snow and the Blackhood title.',
      '**Singleplayer**: *A hamlet* (8), *A village* (12), *A large village* (16), *A town* (20) — each shows its thaw day. **Enter the village**, or return to an unfinished one.',
      '**Multiplayer**: *Host a village* / *Join a village* (disabled).',
      'A rules summary, your past villages with role and result, and (for admins) the character editor.',
    ] },
    { t: 'h2', v: 'The arrival' },
    { t: 'p', v: 'The snowy road and the village name → the drawn host introduces themself, with their style → up to six villagers step forward with a first line, stage direction and their looks → a note is slipped under your door with your role, its skill and (for the killer) the manner. Skippable at any time.' },
    { t: 'h2', v: 'The village screen' },
    { t: 'ul', v: [
      '**Top bar**: village, day, phase, the thaw day, the host, and *Show looks* (adds everyone\'s looks to their cards — needed for clues).',
      '**The square**: everyone on a ring around the well (the gallows during votes), you at the bottom. Cards show portrait, name, title and chips: your certain knowledge (Confessor, Gravedigger, Twin), public role claims, the Matchmaker\'s ♥, the plague mark, how the dead died, and votes after a verdict. Large villages use compact cards.',
      '**Left**: your role card (and manner), today\'s event, the clues so far, and your private notes.',
      '**Right**: the chronicle, revealed line by line (*show all* skips ahead).',
      '**Bottom**: what you must do now — every night skill (one or two picks, optional skills can be skipped), the confession, the morning summary, speaking (accuse, agree, defend, claim any role, reveal as Confessor, say what you saw, keep quiet; the Monk can only keep silent), the vote (abstain unless the Witchfinder hosts; the Judge\'s pardon), the Hunter\'s shot, the verdict, or *Skip to the end* when dead.',
    ] },

    { t: 'h1', v: '5. Engine' },
    { t: 'ul', v: [
      '**VillageGame** — `Create` builds the village (written characters first, generated townsfolk for the rest), draws host, manner, name, looks and the deck, writes the role notes and starts the first night. `Run` drives the phases Night → Dawn → (HunterShot) → Discussion → Vote → Verdict and stops whenever the human must act. A match without a human plays itself to the end (the simulator). Human moves: `NightAct`, `Confess`, `Continue`, `Speak`, `CastVote`, `Pardon`, `HunterShoot`, `WatchToEnd`; every move is validated (`VillageRuleException`).',
      '**Night resolution** follows a fixed order (see the rules): binding, bell/blizzard, the Innkeeper, the attack against every protection, information, poison, and death side-effects (Gravedigger, Apprentice, grief, Hunter).',
      '**VillageAi** — each NPC keeps a suspicion value for everyone, updated only from what that seat could know: accusations weighted by trust in the speaker, defences, claims and reveals checked against certain knowledge (liars are exposed), dueling Confessors, night findings (Beggar/Tracker leads), clues, who was killed after pointing at someone, and visible tells. Every NPC weighs words slightly differently, so votes do not move as one mob. Traits shape every choice. The killer passes as an honest villager and lies only when cornered.',
      '**VillageView** — the per-seat view and the pending action (`PendingAction`: kind, legal targets, picks, optional, info, pardon).',
      '**Rng** — deterministic and saved in the match, so a game continues identically after a reload.',
    ] },

    { t: 'h1', v: '6. API' },
    { t: 'table', head: ['Endpoint', 'Purpose'], widths: [4, 6], rows: [
      ['`POST /api/auth/register · login · logout`, `GET /api/auth/me`', 'Accounts'],
      ['`POST /api/village/matches` `{ players: 8–20 }`', 'Enter a new village'],
      ['`GET /api/village/matches`', 'Your recent villages'],
      ['`GET /api/village/matches/{id}`', 'The player\'s view'],
      ['`POST /api/village/matches/{id}/intro-complete`', 'The arrival was watched or skipped'],
      ['`POST /api/village/matches/{id}/act`', 'One move: `night` (target, target2), `confess`, `continue`, `speak` (statement, target, target2, role), `vote`, `pardon`, `shoot`, `watch`'],
      ['`GET /api/admin/logs`, `/api/admin/logs/{matchId}`', 'Play-by-play logs (Admin)'],
      ['`/api/characters…`, `/api/admin/characters…`', 'Portraits; the character editor (Admin)'],
    ] },

    { t: 'h1', v: '7. Database and logs' },
    { t: 'ul', v: [
      'Matches are stored as JSON in `Matches.StateJson` with `Game = "Village"`. Villages from the earlier Hooded version no longer load and are skipped.',
      'Every move is logged in `GameLogs`: roles, host, manner and looks at the start, each action, the public events, the private notes (night findings, confessions) and the result.',
    ] },

    { t: 'h1', v: '8. Tests and balance' },
    { t: 'ul', v: [
      'Rule tests: the deck at every size, townsfolk filling, hidden roles, the killer\'s night, confession and the Strangler\'s disguise, the Healer, the Watchman, hanging the killer, the Witchfinder, clues match the killer, JSON round-trip.',
      'A scripted human plays 16 roles under all five hosts in 20-person villages to the end.',
      'Simulation: 500 NPC-only games per size. Killer win rate ≈ **43% (8)**, **39% (12)**, **42% (16)**, **45% (20)**. The test keeps it between 30% and 60%.',
    ] },

    { t: 'h1', v: '9. History' },
    { t: 'p', v: 'The project started as secret roles at a market, became an inn with tavern games (*Gifts*, *Bones* — kept on the local branch `inn-prototype`), then a classic Mafia village with several Hooded, and is now a one-killer village with a host.' },

    { t: 'h1', v: '10. Known limits and next steps' },
    { t: 'ul', v: [
      'Multiplayer (people and NPCs in one village).',
      'Some written character lines still mention the old inn — to rewrite in the editor.',
      'Character special abilities (“The Strange”) are described but unused.',
      'Portraits are tinted silhouettes until real art exists; hosts have no portraits yet.',
      'More roles and manners, sound, richer night scenes.',
    ] },
  ],
}

module.exports = {
  'Blackhood-Documentation-EN.docx': docsEn,
}
