# Blackhood

Средновековна игра на **Мафия** в браузъра: затрупано от сняг село, тайни роли, нощи на убийства и дни на обвинения. Сингълплейър срещу NPC селяни; мултиплейърът е в менюто, но засега е празен. Самата игра е изцяло на английски.

> Старата версия със страноприемницата (Gifts, Bones) е запазена в локалния клон `inn-prototype`.

📜 **Правила и документация (Word):**
- Правила: [English](docs/Blackhood-Rules-EN.docx) · [Български](docs/Blackhood-Rules-BG.docx)
- Документация на проекта: [English](docs/Blackhood-Documentation-EN.docx) · [Български](docs/Blackhood-Documentation-BG.docx)
- Най-ранни бележки (от първия прототип): [BG](docs/progress.bg.md) · [EN](docs/progress.en.md)

## Структура

| Папка | Какво е | С какво се отваря |
|---|---|---|
| `Blackhood.sln` | C# решението | **Visual Studio** |
| `src/Blackhood.Engine` | Чиста логика: `Village/` (състояние, правила и фази, NPC AI, изглед) | |
| `src/Blackhood.Data` | EF Core **code-first**: потребители, партии, логове, персонажи; миграциите са в `Migrations/` | |
| `src/Blackhood.Api` | ASP.NET Core API: вход, село (`/api/village`), логове, админ на персонажите | |
| `tests/Blackhood.Engine.Tests` | xUnit: правилата + симулация на цели села AI срещу AI (7/9/11 души) | |
| `client/` | React + Vite + TypeScript: главно меню, пристигане в селото, екран на селото, админ | **VS Code** |
| `content/characters/` | Персонажите като JSON, на английски — пълнят празна база (P01–P13 играят като селяни) | |
| `content/portraits/` | Качените портрети | |
| `tools/` | Внос на листовете, английски превод, генератор на Word документите (`node tools/word-docs/build.js`) | |

## Пускане с един клик (за тестване)

- **Двоен клик на `Start Blackhood.cmd`** (или на прекия път **Blackhood** на десктопа): пуска API-то и клиента в два минимизирани прозореца, изчаква ги и отваря играта в браузъра. Ако API-то вече върви от Visual Studio, ползва него.
- **`Stop Blackhood.cmd`** (или **Stop Blackhood** на десктопа) спира и двете.
- Преките пътища се създават наново с `tools/run/create-shortcuts.ps1`.

## Пускане ръчно

**1. API** — във Visual Studio: стартов проект `Blackhood.Api`, профил **http**, F5. Или:

```powershell
dotnet run --project src/Blackhood.Api --launch-profile http
```

API-то слуша на `http://localhost:5125`. В Development при старт:
- прилага миграциите към SQL Server LocalDB `(localdb)\MSSQLLocalDB`, база `Blackhood`
- внася от `content/characters/` персонажите, които ги няма в базата
- дава роля Admin на потребителите от `Admin:Users`

**2. Клиент** — в отделен терминал (или в терминала на VS Code):

```powershell
cd client
npm install
npm run dev
```

Отвори `http://localhost:5173`. Vite проксира `/api` към API-то, така че cookie-то за вход работи без CORS.

## Нова миграция (code-first)

След промяна в ентититата (`src/Blackhood.Data`):

```powershell
dotnet ef migrations add ИмеНаПромяната -p src/Blackhood.Data -s src/Blackhood.Api
```

Базата се обновява сама при следващо пускане на API-то.

## Проблеми

**`Cannot create file 'C:\Users\<ти>\Blackhood.mdf' because it already exists`** при старт на API-то.
LocalDB инстанцията е „забравила“ базата, но файловете ѝ са още на диска. Закачи ги обратно (данните се запазват):

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -Q "CREATE DATABASE [Blackhood] ON (FILENAME = N'$env:USERPROFILE\Blackhood.mdf'), (FILENAME = N'$env:USERPROFILE\Blackhood_log.ldf') FOR ATTACH;"
```

Ако не ти трябват данните, изтрий двата файла `Blackhood.mdf` и `Blackhood_log.ldf` от `%USERPROFILE%` — API-то ще създаде базата наново и ще внесе персонажите.

## Тестов акаунт (само локално)

| Име | Имейл | Парола | Роля |
|---|---|---|---|
| `tester` | `tester@blackhood.test` | `candlelight42` | Admin |
| `quick` | `quick@blackhood.test` | `1` | — |

В Development паролата при регистрация няма ограничения (може и „1“).

## Логове на игрите

Всяко село пише ред по ред в таблицата `GameLogs`: начало с ролите, всеки ход на играча, събитията, грешките, тайните нощни отчети и резултата. Админите ги виждат на `GET /api/admin/logs` и `GET /api/admin/logs/{matchId}`.

Админите виждат линк **Персонажи** в главното меню → `/admin`.
