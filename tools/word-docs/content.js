// Content of the Word documents. Blocks: h1, h2, p, note, ul, ol, table.
// Inline: **bold**, *italic*, `code`.

const date = '29 Nov 2026'
const dateBg = '29.11.2026'

// =====================================================================================
// RULES — ENGLISH
// =====================================================================================
const rulesEn = {
  title: 'Blackhood',
  subtitle: `A medieval Mafia game in a snowed-in village · rules v1.0 · ${date}`,
  header: 'Blackhood — rules',
  blocks: [
    { t: 'h1', v: '1. The idea' },
    { t: 'p', v: 'Snow closes the only pass. Until the thaw nobody can leave the village — and some of its people wear **black hoods** at night. Every night the Hooded kill one villager. Every day the village gathers in the square, argues, and hangs one person it suspects.' },
    { t: 'p', v: 'Blackhood is the classic *Mafia* (or *Werewolf*) party game: a small, informed, murderous minority against a large majority that knows nothing except what it sees and hears. Anyone may lie.' },

    { t: 'h1', v: '2. Village sizes and roles' },
    { t: 'p', v: 'In singleplayer you play one seat; every other seat is an NPC villager drawn from the published characters.' },
    { t: 'table', head: ['Size', 'Souls', 'Hooded', 'Healer', 'Inquisitor', 'Hunter', 'Villagers'], widths: [2, 1, 1, 1, 1, 1, 1], rows: [
      ['A hamlet', '7', '2', '1', '1', '—', '3'],
      ['A village', '9', '2', '1', '1', '1', '4'],
      ['A town', '11', '3', '1', '1', '1', '5'],
    ] },
    { t: 'table', head: ['Role', 'Team', 'Power'], widths: [2, 2, 7], rows: [
      ['**Hooded**', 'Hooded', 'Know each other from the start. Every night they choose together one person to kill. They can never kill one of their own.'],
      ['**Healer**', 'Village', 'Every night protects one person (may be themself) from the knife. Never the same person two nights in a row.'],
      ['**Inquisitor**', 'Village', 'Every night questions one person and learns privately whether they wear the hood.'],
      ['**Hunter**', 'Village', 'No night power. When the Hunter dies — killed, hanged or shot — they immediately shoot one person, who dies too.'],
      ['**Villager**', 'Village', 'No power. Eyes, voice and a vote.'],
    ] },

    { t: 'h1', v: '3. Winning' },
    { t: 'ul', v: [
      '**The village wins** when every Hooded is dead.',
      '**The Hooded win** when they are at least as many as everyone else alive.',
      'If the village has not settled it by the end of **day 12**, the snow never melts and the Hooded win.',
      'You win or lose with your team — even if you are already dead.',
    ] },

    { t: 'h1', v: '4. One day and one night' },
    { t: 'ol', v: [
      '**Night.** The Hooded choose a victim, the Healer chooses whom to protect, the Inquisitor chooses whom to question. Everyone else sleeps.',
      '**Dawn.** If the victim was protected, nobody dies (“a door was found splintered”). Otherwise the victim is found dead and **their role is revealed**. The Inquisitor reads their answer in private notes.',
      '**The square.** Two rounds of talk, everyone in turn. On your turn you may: **accuse** someone, **agree** with an accusation already made today, **defend** someone, **claim a role** (“I am the Healer”), announce an **inquiry** (“I am the Inquisitor — X wears the hood / X is clean”), or **keep quiet**. Claims and inquiries may be lies.',
      '**The vote.** Everyone alive votes for one person or abstains. The single highest count is hanged at dusk; a **tie hangs nobody**. The hanged person\'s role is revealed.',
      '**The Hunter\'s shot.** Whenever the Hunter dies, they shoot before anything else happens.',
    ] },
    { t: 'note', v: 'The first night already has a victim: the village wakes to its first death on day 1.' },

    { t: 'h1', v: '5. Reading the village' },
    { t: 'ul', v: [
      '**Tells.** A Hooded who lies may betray themself with a gesture written in the chronicle (“Silas Crowe spins the coin between his knuckles.”). Cunning characters sometimes fake a tell when they tell the truth.',
      '**The dead speak once.** Every death reveals a role. Who defended a dead Hooded? Who pushed the rope onto an innocent?',
      '**Two Inquisitors** cannot both be honest. The real one knows the other is lying.',
      '**Replies.** An accused villager answers in their own words — once a day.',
    ] },

    { t: 'h1', v: '6. When you are dead' },
    { t: 'p', v: 'The dead keep watching: dawns and verdicts still wait for you, and the chronicle goes on. At any moment you may choose **Skip to the end** and see how the story of the village finishes.' },
  ],
}

// =====================================================================================
// RULES — BULGARIAN
// =====================================================================================
const rulesBg = {
  title: 'Blackhood',
  subtitle: `Средновековна игра на Мафия в затрупано от сняг село · правила v1.0 · ${dateBg}`,
  header: 'Blackhood — правила',
  blocks: [
    { t: 'h1', v: '1. Идеята' },
    { t: 'p', v: 'Снегът затваря единствения проход. Докато не се стопи, никой не може да напусне селото — а някои от хората му нощем носят **черни качулки**. Всяка нощ Качулатите (Hooded) убиват по един селянин. Всеки ден селото се събира на площада, спори и обесва един човек, когото подозира.' },
    { t: 'p', v: 'Blackhood е класическата игра *Мафия* (*Върколак*): малко, информирано и смъртоносно малцинство срещу голямо мнозинство, което знае само каквото вижда и чува. Всеки може да лъже.' },
    { t: 'note', v: 'Самата игра е изцяло на английски; тук имената на ролите са дадени и в оригинал.' },

    { t: 'h1', v: '2. Размери на селото и роли' },
    { t: 'p', v: 'В сингълплейър играеш едно място; всички останали са NPC селяни, изтеглени от публикуваните герои.' },
    { t: 'table', head: ['Размер', 'Души', 'Hooded', 'Healer', 'Inquisitor', 'Hunter', 'Villagers'], widths: [2, 1, 1, 1, 1, 1, 1], rows: [
      ['A hamlet (махала)', '7', '2', '1', '1', '—', '3'],
      ['A village (село)', '9', '2', '1', '1', '1', '4'],
      ['A town (градче)', '11', '3', '1', '1', '1', '5'],
    ] },
    { t: 'table', head: ['Роля', 'Отбор', 'Сила'], widths: [2, 2, 7], rows: [
      ['**Hooded** (Качулат)', 'Качулатите', 'Познават се от самото начало. Всяка нощ заедно избират кого да убият. Никога не могат да убият свой.'],
      ['**Healer** (Лечител)', 'Селото', 'Всяка нощ пази един човек (може и себе си) от ножа. Никога един и същи две нощи подред.'],
      ['**Inquisitor** (Инквизитор)', 'Селото', 'Всяка нощ разпитва един човек и научава насаме дали носи качулка.'],
      ['**Hunter** (Ловец)', 'Селото', 'Няма нощна сила. Когато умре — убит, обесен или застрелян — веднага застрелва някого, който също умира.'],
      ['**Villager** (Селянин)', 'Селото', 'Без сила. Очи, глас и глас при гласуване.'],
    ] },

    { t: 'h1', v: '3. Победа' },
    { t: 'ul', v: [
      '**Селото печели**, когато всички Качулати са мъртви.',
      '**Качулатите печелят**, когато са поне колкото всички останали живи.',
      'Ако до края на **ден 12** нищо не е решено, снегът не се стопява и Качулатите печелят.',
      'Печелиш или губиш с отбора си — дори ако вече си мъртъв.',
    ] },

    { t: 'h1', v: '4. Един ден и една нощ' },
    { t: 'ol', v: [
      '**Нощ.** Качулатите избират жертва, Лечителят избира кого да пази, Инквизиторът — кого да разпита. Всички други спят.',
      '**Зазоряване.** Ако жертвата е била опазена, никой не умира („една врата е намерена разбита“). Иначе жертвата е намерена мъртва и **ролята ѝ се разкрива**. Инквизиторът чете отговора си в личните бележки.',
      '**Площадът.** Два кръга разговор, всеки по ред. На твой ред можеш: да **обвиниш** някого, да се **съгласиш** с вече направено днес обвинение, да **защитиш** някого, да **обявиш роля** („Аз съм Лечителят“), да обявиш **разпит** („Аз съм Инквизиторът — X носи качулка / X е чист“) или да **замълчиш**. Обявените роли и разпити могат да са лъжа.',
      '**Гласуване.** Всеки жив гласува за един човек или се въздържа. Единственият с най-много гласове е обесен по здрач; при **равенство никой не се обесва**. Ролята на обесения се разкрива.',
      '**Изстрелът на Ловеца.** Когато Ловецът умре, той стреля преди всичко друго.',
    ] },
    { t: 'note', v: 'Още първата нощ има жертва: селото се събужда с първата си смърт на ден 1.' },

    { t: 'h1', v: '5. Как да четеш селото' },
    { t: 'ul', v: [
      '**Издайнически жестове (tells).** Качулат, който лъже, може да се издаде с жест, записан в хрониката („Silas Crowe върти монетата между кокалчетата си.“). Хитрите герои понякога имитират жеста, когато казват истината.',
      '**Мъртвите говорят веднъж.** Всяка смърт разкрива роля. Кой защити мъртъв Качулат? Кой бутна въжето към невинен?',
      '**Двама Инквизитори** не могат и двамата да са честни. Истинският знае, че другият лъже.',
      '**Отговори.** Обвиненият NPC отговаря със свои думи — веднъж на ден.',
    ] },

    { t: 'h1', v: '6. Когато си мъртъв' },
    { t: 'p', v: 'Мъртвите продължават да гледат: зазоряванията и присъдите още те чакат, хрониката продължава. Във всеки момент можеш да избереш **Skip to the end** и да видиш как свършва историята на селото.' },
  ],
}

// =====================================================================================
// DOCUMENTATION — ENGLISH
// =====================================================================================
const docsEn = {
  title: 'Blackhood',
  subtitle: `Project documentation — what has been built so far · ${date}`,
  header: 'Blackhood — documentation',
  blocks: [
    { t: 'h1', v: '1. Overview' },
    { t: 'p', v: 'Blackhood is a browser game: a medieval **Mafia** game in a snowed-in village. You walk into the village, meet its people, receive a secret role, and survive nights of murder and days of accusation (see the separate rules document). Singleplayer is playable; the multiplayer options are in the menu but empty for now.' },
    { t: 'p', v: 'The whole game is in **English**: interface, villagers and content.' },
    { t: 'note', v: 'Earlier versions set the game in an inn (the tavern games *Gifts* and *Bones*). That work is kept on the local git branch `inn-prototype`; it is not part of Blackhood any more.' },
    { t: 'table', head: ['Layer', 'Technology', 'Opened with'], widths: [2, 5, 2], rows: [
      ['Game logic', 'C# class library `Blackhood.Engine`, .NET 10', 'Visual Studio'],
      ['Data', 'EF Core 10 code-first, SQL Server LocalDB', 'Visual Studio'],
      ['API', 'ASP.NET Core minimal APIs, Identity (cookie)', 'Visual Studio'],
      ['Client', 'React 19 + Vite + TypeScript', 'VS Code'],
      ['Tests', 'xUnit `Blackhood.Engine.Tests` (rules + AI simulation)', 'Visual Studio'],
      ['Content', 'JSON in `content/characters/`, portraits in `content/portraits/`', 'Admin editor'],
    ] },
    { t: 'note', v: 'The server is authoritative: the full match state never leaves it. The client receives only what the player may see — other roles stay hidden until death or the end of the game.' },

    { t: 'h1', v: '2. Solution layout' },
    { t: 'table', head: ['Folder', 'Contents'], widths: [3, 7], rows: [
      ['`src/Blackhood.Engine`', 'Pure game logic. `Village/` holds the state (State.cs), the rules and phase loop (VillageGame, VillageRules), the NPC AI (VillageAi) and the per-seat view (VillageView). `Rng` is a saveable random generator; `Characters.cs` holds the traits and tells the AI reads.'],
      ['`src/Blackhood.Data`', 'DbContext, entities, migrations, character model, validator and JSON import/export.'],
      ['`src/Blackhood.Api`', 'Endpoints: auth, village, characters, admin, game logs; startup migration and seeding.'],
      ['`tests/Blackhood.Engine.Tests`', 'Rule tests and AI-vs-AI simulation of whole villages.'],
      ['`client/`', 'Main menu, the arrival, the village screen, admin character editor.'],
      ['`content/`', '18 characters as JSON (P01–P13 play as villagers); portraits.'],
      ['`tools/`', 'Word generator (`word-docs`), one-click launcher (`run`), content tools.'],
      ['`docs/`', 'These documents.'],
    ] },

    { t: 'h1', v: '3. Running it' },
    { t: 'ol', v: [
      '**One click** — the desktop shortcut **Blackhood** (or `Start Blackhood.cmd` in the project folder) starts the API and the client in minimised windows and opens http://localhost:5173. **Stop Blackhood** closes them.',
      '**Visual Studio** — `Blackhood.Api` is the startup project; choose the **http** profile and press F5. It migrates the LocalDB database, imports missing characters and gives the Admin role to the configured users.',
      '**VS Code** — `cd client`, `npm install`, `npm run dev`.',
      '**Test accounts** (local only): `tester` / `candlelight42` (Admin), `quick` / `1`. In development any password is accepted at registration.',
      '**Tests** — Test Explorer in Visual Studio, or `dotnet test`.',
    ] },

    { t: 'h1', v: '4. The main menu' },
    { t: 'ul', v: [
      'Night sky, moon and falling snow; the Blackhood title.',
      '**Singleplayer**: choose the size — *A hamlet* (7), *A village* (9), *A town* (11) — and **Enter the village**. An unfinished village can be resumed.',
      '**Multiplayer**: *Host a village* and *Join a village* are present but disabled.',
      'A short rules summary, and your past villages with role and result.',
      'Admins see a link to the character editor.',
    ] },

    { t: 'h1', v: '5. The arrival' },
    { t: 'p', v: 'Every game opens with a skippable scene: the snowy road and the name of the village → the villagers step forward one by one with their first line, stage direction and one visible habit → a sealed note is slipped under your door; you unfold it to see your role (the Hooded also see their brothers).' },

    { t: 'h1', v: '6. The village screen' },
    { t: 'ul', v: [
      '**The square** in the centre: every villager on a ring around the well (the gallows during votes), you at the bottom. Cards show portrait, name, title and chips: revealed roles of the dead and how they died, public role claims, your own Inquisitor results, votes after a verdict. The screen turns dark blue at night.',
      '**Left**: your role card and your private notes (night results, saves, partners).',
      '**Right**: the **chronicle** — every statement, reply, tell, death and vote, revealed line by line for pacing (“show all” skips ahead).',
      '**Bottom**: what you must do now — choose a victim / patient / suspect at night, read the dawn, speak (accuse, agree, defend, claim a role, announce an inquiry, keep quiet), vote or abstain, shoot as the dying Hunter, read the verdict, or skip to the end when dead.',
      'Deaths flash red on the card before it turns grey.',
    ] },

    { t: 'h1', v: '7. Engine' },
    { t: 'ul', v: [
      '**VillageGame** — the phase loop Night → Dawn → (Hunter shot) → Discussion (2 rounds) → Vote → Verdict → Night… NPC seats act automatically; the loop stops whenever the human must act. A match without a human plays itself to the end (used by the simulator). Every move is validated (`VillageRuleException`).',
      '**VillageAi** — every NPC keeps its own suspicion of everyone, fed only by what that seat could know: accusations weighted by the speaker\'s credibility, defences, claims and inquiries (and contradictions — two Inquisitors, a claim of *my* role), revealed roles of the dead (who defended a dead Hooded, who voted an innocent to the rope), and visible tells. Traits shape every choice: bold characters speak up, loyal ones defend, vengeful ones strike back, cunning Hooded fake an Inquisitor or counter-claim, the Healer protects a claimed Inquisitor, the Hunter shoots the top suspect.',
      '**VillageView** — what one seat may see, plus the pending action and its legal targets.',
      '**Rng** — deterministic and saved in the match, so a game continues identically after a reload.',
    ] },

    { t: 'h1', v: '8. API' },
    { t: 'table', head: ['Endpoint', 'Purpose'], widths: [4, 6], rows: [
      ['`POST /api/auth/register · login · logout`, `GET /api/auth/me`', 'Accounts'],
      ['`POST /api/village/matches` `{ players: 7|9|11 }`', 'Enter a new village'],
      ['`GET /api/village/matches`', 'Your recent villages (for the menu)'],
      ['`GET /api/village/matches/{id}`', 'The player\'s view'],
      ['`POST /api/village/matches/{id}/intro-complete`', 'The arrival was watched or skipped'],
      ['`POST /api/village/matches/{id}/act`', 'One move: `night`, `continue`, `speak`, `vote`, `shoot`, `watch`'],
      ['`GET /api/admin/logs`, `/api/admin/logs/{matchId}`', 'Play-by-play logs (Admin)'],
      ['`/api/characters…`, `/api/admin/characters…`', 'Portraits; the character editor (Admin)'],
    ] },

    { t: 'h1', v: '9. Database and logs' },
    { t: 'ul', v: [
      'Matches are stored as JSON (`Matches.StateJson`) with `Game = "Village"`.',
      'Every move is logged in `GameLogs`: the full role list at the start, each action, the public events, the **private night notes** (who was saved, what the Inquisitor learned) and the result — so any game can be replayed and analysed afterwards.',
    ] },

    { t: 'h1', v: '10. Tests and balance' },
    { t: 'ul', v: [
      'Rule tests: role counts per size, hidden roles, the Hooded kill (never a brother), the Healer save and the no-repeat rule, Inquisitor results, speaking out of turn, the Hunter\'s shot (NPC and human), skipping to the end, JSON round-trip.',
      'A scripted human plays every role at every size to the end.',
      'Simulation, 400 NPC-only villages per size — Hooded win rate: **7 souls ≈ 68%**, **9 ≈ 30%**, **11 ≈ 35%** (the test keeps it between 25% and 75%).',
    ] },

    { t: 'h1', v: '11. Known limits and next steps' },
    { t: 'ul', v: [
      'Balance differs by size (the hamlet favours the Hooded, the village and the town favour the village) — to be tuned.',
      'Some character lines still mention the old inn (e.g. death lines about the tavern) — content to rewrite in the editor.',
      'Character special abilities (“The Strange”) are described but not used yet.',
      'Portraits are tinted silhouettes until real art exists.',
      'Next: multiplayer, more roles, sound, richer night scenes.',
    ] },
  ],
}

// =====================================================================================
// DOCUMENTATION — BULGARIAN
// =====================================================================================
const docsBg = {
  title: 'Blackhood',
  subtitle: `Документация на проекта — какво е направено досега · ${dateBg}`,
  header: 'Blackhood — документация',
  blocks: [
    { t: 'h1', v: '1. Обзор' },
    { t: 'p', v: 'Blackhood е браузърна игра: средновековна **Мафия** в затрупано от сняг село. Влизаш в селото, запознаваш се с хората, получаваш тайна роля и оцеляваш през нощи на убийства и дни на обвинения (виж отделния документ с правилата). Сингълплейърът е готов; опциите за мултиплейър са в менюто, но засега са празни.' },
    { t: 'p', v: 'Цялата игра е на **английски**: интерфейс, селяни и съдържание.' },
    { t: 'note', v: 'По-ранните версии бяха в страноприемница (игрите *Gifts* и *Bones*). Тази работа е запазена в локалния git клон `inn-prototype`; вече не е част от Blackhood.' },
    { t: 'table', head: ['Слой', 'Технология', 'Отваря се с'], widths: [2, 5, 2], rows: [
      ['Логика на играта', 'C# библиотека `Blackhood.Engine`, .NET 10', 'Visual Studio'],
      ['Данни', 'EF Core 10 code-first, SQL Server LocalDB', 'Visual Studio'],
      ['API', 'ASP.NET Core minimal APIs, Identity (бисквитка)', 'Visual Studio'],
      ['Клиент', 'React 19 + Vite + TypeScript', 'VS Code'],
      ['Тестове', 'xUnit `Blackhood.Engine.Tests` (правила + AI симулация)', 'Visual Studio'],
      ['Съдържание', 'JSON в `content/characters/`, портрети в `content/portraits/`', 'Админ редактор'],
    ] },
    { t: 'note', v: 'Сървърът е авторитетен: пълното състояние на играта не го напуска. Клиентът получава само каквото играчът има право да види — чуждите роли остават скрити до смъртта или края на играта.' },

    { t: 'h1', v: '2. Структура' },
    { t: 'table', head: ['Папка', 'Съдържание'], widths: [3, 7], rows: [
      ['`src/Blackhood.Engine`', 'Чиста логика. `Village/` съдържа състоянието (State.cs), правилата и цикъла на фазите (VillageGame, VillageRules), AI на NPC-тата (VillageAi) и изгледа за едно място (VillageView). `Rng` е запазваем генератор на случайни числа; `Characters.cs` — чертите и жестовете, които AI-ът чете.'],
      ['`src/Blackhood.Data`', 'DbContext, entities, миграции, модел на героите, валидатор и JSON импорт/експорт.'],
      ['`src/Blackhood.Api`', 'Endpoints: auth, village, characters, admin, логове; миграция и seed при старт.'],
      ['`tests/Blackhood.Engine.Tests`', 'Тестове на правилата и AI-срещу-AI симулация на цели села.'],
      ['`client/`', 'Главно меню, пристигането, екранът на селото, админ редактор на герои.'],
      ['`content/`', '18 героя в JSON (P01–P13 играят като селяни); портрети.'],
      ['`tools/`', 'Генератор на Word (`word-docs`), стартер с един клик (`run`), инструменти за съдържание.'],
      ['`docs/`', 'Тези документи.'],
    ] },

    { t: 'h1', v: '3. Пускане' },
    { t: 'ol', v: [
      '**С един клик** — пряк път **Blackhood** на десктопа (или `Start Blackhood.cmd` в папката на проекта) пуска API-то и клиента в минимизирани прозорци и отваря http://localhost:5173. **Stop Blackhood** ги спира.',
      '**Visual Studio** — `Blackhood.Api` е стартовият проект; избери профила **http** и натисни F5. Мигрира LocalDB базата, импортира липсващите герои и дава Admin роля на конфигурираните потребители.',
      '**VS Code** — `cd client`, `npm install`, `npm run dev`.',
      '**Тестови акаунти** (само локално): `tester` / `candlelight42` (Admin), `quick` / `1`. В development се приема всякаква парола при регистрация.',
      '**Тестове** — Test Explorer във Visual Studio или `dotnet test`.',
    ] },

    { t: 'h1', v: '4. Главното меню' },
    { t: 'ul', v: [
      'Нощно небе, луна и падащ сняг; заглавието Blackhood.',
      '**Singleplayer**: избираш размер — *A hamlet* (7), *A village* (9), *A town* (11) — и **Enter the village**. Недовършено село може да се продължи.',
      '**Multiplayer**: *Host a village* и *Join a village* са налични, но изключени.',
      'Кратко резюме на правилата и минали села с роля и резултат.',
      'Админите виждат връзка към редактора на герои.',
    ] },

    { t: 'h1', v: '5. Пристигането' },
    { t: 'p', v: 'Всяка игра започва със сцена, която може да се прескочи: заснеженият път и името на селото → селяните излизат един по един с първа реплика, сценична бележка и един видим навик → под вратата ти пъхват запечатана бележка; разгъваш я и виждаш ролята си (Качулатите виждат и братята си).' },

    { t: 'h1', v: '6. Екранът на селото' },
    { t: 'ul', v: [
      '**Площадът** в средата: всички селяни в кръг около кладенеца (бесилото по време на гласуване), ти си долу. Картите показват портрет, име, титла и етикети: разкритите роли на мъртвите и как са умрели, публично обявени роли, твоите резултати като Инквизитор, гласове след присъда. Нощем екранът потъмнява в синьо.',
      '**Вляво**: картата с ролята ти и личните ти бележки (нощни резултати, спасявания, партньори).',
      '**Вдясно**: **хрониката** — всяко изказване, отговор, жест, смърт и гласуване, показвани ред по ред за ритъм („show all“ прескача напред).',
      '**Долу**: какво трябва да направиш сега — да избереш жертва / пациент / заподозрян нощем, да прочетеш зазоряването, да говориш (обвини, съгласи се, защити, обяви роля, обяви разпит, замълчи), да гласуваш или да се въздържиш, да стреляш като умиращ Ловец, да прочетеш присъдата или да прескочиш до края, когато си мъртъв.',
      'При смърт картата пламва в червено, преди да посивее.',
    ] },

    { t: 'h1', v: '7. Двигателят' },
    { t: 'ul', v: [
      '**VillageGame** — цикълът Нощ → Зазоряване → (изстрел на Ловеца) → Обсъждане (2 кръга) → Гласуване → Присъда → Нощ… NPC местата действат сами; цикълът спира, когато човекът трябва да действа. Игра без човек се изиграва до край (за симулатора). Всеки ход се валидира (`VillageRuleException`).',
      '**VillageAi** — всеки NPC пази свое подозрение към всеки друг, захранвано само от това, което това място може да знае: обвинения, претеглени по доверието към говорещия, защити, обявени роли и разпити (и противоречия — двама Инквизитори, някой обявява *моята* роля), разкритите роли на мъртвите (кой защити мъртъв Качулат, кой гласува невинен на въжето) и видимите жестове. Чертите оформят всеки избор: смелите говорят, лоялните защитават, отмъстителните връщат удара, хитрите Качулати се правят на Инквизитор или контрират, Лечителят пази обявен Инквизитор, Ловецът стреля по най-подозрителния.',
      '**VillageView** — какво вижда едно място, плюс чакащото действие и позволените цели.',
      '**Rng** — детерминиран и записан в играта, така че тя продължава еднакво след презареждане.',
    ] },

    { t: 'h1', v: '8. API' },
    { t: 'table', head: ['Endpoint', 'Предназначение'], widths: [4, 6], rows: [
      ['`POST /api/auth/register · login · logout`, `GET /api/auth/me`', 'Акаунти'],
      ['`POST /api/village/matches` `{ players: 7|9|11 }`', 'Влизане в ново село'],
      ['`GET /api/village/matches`', 'Последните ти села (за менюто)'],
      ['`GET /api/village/matches/{id}`', 'Изгледът на играча'],
      ['`POST /api/village/matches/{id}/intro-complete`', 'Пристигането е изгледано или прескочено'],
      ['`POST /api/village/matches/{id}/act`', 'Един ход: `night`, `continue`, `speak`, `vote`, `shoot`, `watch`'],
      ['`GET /api/admin/logs`, `/api/admin/logs/{matchId}`', 'Логове ход по ход (Admin)'],
      ['`/api/characters…`, `/api/admin/characters…`', 'Портрети; редактор на герои (Admin)'],
    ] },

    { t: 'h1', v: '9. База и логове' },
    { t: 'ul', v: [
      'Игрите се пазят като JSON (`Matches.StateJson`) с `Game = "Village"`.',
      'Всеки ход се записва в `GameLogs`: пълният списък с роли в началото, всяко действие, публичните събития, **личните нощни бележки** (кой е спасен, какво е научил Инквизиторът) и резултатът — така всяка игра може да се преиграе и анализира.',
    ] },

    { t: 'h1', v: '10. Тестове и баланс' },
    { t: 'ul', v: [
      'Тестове на правилата: брой роли по размер, скрити роли, убийството на Качулатите (никога свой), спасяване от Лечителя и забраната за повторение, резултати на Инквизитора, говорене извън ред, изстрелът на Ловеца (NPC и човек), прескачане до края, JSON запис и четене.',
      'Скриптиран човек изиграва всяка роля във всеки размер до край.',
      'Симулация, 400 села само с NPC-та на размер — процент победи на Качулатите: **7 души ≈ 68%**, **9 ≈ 30%**, **11 ≈ 35%** (тестът го държи между 25% и 75%).',
    ] },

    { t: 'h1', v: '11. Известни ограничения и следващи стъпки' },
    { t: 'ul', v: [
      'Балансът се различава по размер (махалата е в полза на Качулатите, селото и градчето — в полза на селото) — за донастройване.',
      'Някои реплики на героите още споменават старата страноприемница (напр. предсмъртни реплики за таверната) — съдържание за пренаписване в редактора.',
      'Специалните способности на героите („The Strange“) са описани, но още не се използват.',
      'Портретите са оцветени силуети, докато няма истински арт.',
      'Следва: мултиплейър, още роли, звук, по-богати нощни сцени.',
    ] },
  ],
}

module.exports = {
  'Blackhood-Rules-EN.docx': rulesEn,
  'Blackhood-Rules-BG.docx': rulesBg,
  'Blackhood-Documentation-EN.docx': docsEn,
  'Blackhood-Documentation-BG.docx': docsBg,
}
