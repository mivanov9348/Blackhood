// Design ideas v2: one killer, up to 20 people, a host drawn each game, many roles.
// Bulgarian and English.

const date = '30 Nov 2026'
const dateBg = '30.11.2026'

// =====================================================================================
// БЪЛГАРСКИ
// =====================================================================================
const bg = {
  title: 'Blackhood — Един убиец',
  subtitle: `Идеи v2: средновековно село/град, домакин, до 20 души, много роли · за обсъждане · ${dateBg}`,
  header: 'Blackhood — идеи v2',
  blocks: [
    { t: 'note', v: 'Втора версия на идеите, по твоите решения: само роли (без отбори и фракции), **един убиец**, **до 20 души**, без квартали, различни домакини — но за всяка игра се пада един, ролите на мъртвите **не се разкриват**, има роля, която всеки ден научава точната роля на един човек, убийство през нощта, гласуване вечер.' },

    // ------------------------------------------------------------------
    { t: 'h1', v: '1. Играта накратко' },
    { t: 'p', v: 'В средновековно село (или малък град) до **20 души** е затворено от снега. Сред тях има **един убиец**. Всяка нощ той убива някого — сутринта селото намира тялото. Всяка вечер, преди лягане, селото гласува **кой е убиецът** и обесва един човек. Ако е убиецът — селото печели. Ако не е — нощта идва отново.' },
    { t: 'p', v: 'Всички останали искат едно и също: да хванат убиеца. Но всеки има **своя роля** — свое умение, своя тайна информация — и никой не знае на кого да вярва. Мъртвите не казват кои са били. Всеки може да лъже коя е ролята му.' },
    { t: 'ul', v: [
      '**Един срещу всички** — ясна цел, „кой го направи?“, като криминална история.',
      '**Ролите правят играта** — всяка роля е различен начин да търсиш истината.',
      '**Домакинът разказва** — за всяка игра се пада друг, със свой характер и свой маниер.',
    ] },

    // ------------------------------------------------------------------
    { t: 'h1', v: '2. Денонощието' },
    { t: 'table', head: ['Кога', 'Какво става'], widths: [2, 8], rows: [
      ['**Нощ**', 'Убиецът избира жертва. Ролите с нощни умения действат (Лечител, Кръчмарка, Просяк, Следотърсач…). Всички останали спят.'],
      ['**Сутрин**', 'Домакинът обявява кой е намерен мъртъв — **без да казва ролята му**. Понякога разказва детайл от местопрестъплението (следа, виж §5). Гробарят научава насаме ролята на мъртвия. Ако жертвата е спасена — „никой не умря тази нощ“.'],
      ['**Ден**', 'Изповедникът научава ролята на един човек. Селото говори: обвинения, защити, обявени роли, споделени (или измислени) сведения.'],
      ['**Вечер**', 'Преди лягане всички гласуват: **„Кой е убиецът?“**. Обесва се този с най-много гласове. При равенство — никой. Ролята на обесения **не се казва**; ако играта продължава, всички разбират само, че не е бил убиецът.'],
    ] },
    { t: 'note', v: 'Играта започва с нощ: първата сутрин вече има жертва.' },

    { t: 'h2', v: 'Кой печели' },
    { t: 'ul', v: [
      '**Селото** — щом убиецът умре (обесен, застрелян от Ловеца…).',
      '**Убиецът** — ако останат само той и още един човек, или ако мине последният ден (таванът расте с броя хора — около 10 дни при 20 души).',
    ] },

    { t: 'h2', v: 'Говоренето при много хора' },
    { t: 'p', v: 'При 20 души два пълни кръга са дълги. Предложение: **първи кръг** — всеки казва едно нещо или пропуска (NPC-тата пропускат, ако нямат нищо важно); **втори кръг** — само тези, които са били обвинени, и който иска да отговори. Хрониката групира изказванията, за да се чете лесно.' },

    // ------------------------------------------------------------------
    { t: 'h1', v: '3. Домакините' },
    { t: 'p', v: 'Домакинът е разказвачът: посреща те, представя хората, раздава ролите, води нощта, обявява сутринта, води гласуването и разказва края. Не играе, не може да бъде убит и **никога не лъже**. Има петима; **за всяка игра се пада един на случаен принцип** и се представя още при пристигането. Основните правила са едни и същи — домакините сменят тона и по едно-две малки неща.' },
    { t: 'table', head: ['Домакин', 'Характер', 'Какво е различно'], widths: [3, 3, 6], rows: [
      ['**The Reeve** (Старостата)', 'Строг, кратък, справедлив', 'Чистите правила. Следа — през ден.'],
      ['**The Gravedigger** (Гробарят)', 'Мрачен, мълчалив, вижда телата отблизо', 'Описва всяко тяло подробно → **следа всяка сутрин**. Но не дава последна дума на обесените.'],
      ['**The Abbess** (Игуменката)', 'Милостива, тиха', 'Обвиненият винаги има последна дума. Веднъж на игра спира бесилката, ако мнозинството е на косъм.'],
      ['**The Jester-King** (Шутът-крал)', 'Шумен, непредвидим', '**Събитие всеки ден** (§6). Слуховете, които разказва, са „казват, че…“ — може да са неверни, но той не лъже, че се говорят.'],
      ['**The Witchfinder** (Ловецът на вещици)', 'Жесток, нетърпелив', 'Никой не може да се въздържи при гласуване. При равенство — бесят се **и двамата**. Следи рядко.'],
    ] },

    // ------------------------------------------------------------------
    { t: 'h1', v: '4. Ролите' },
    { t: 'p', v: 'Само роли — без отбори. Всеки, освен убиеца, иска да го хване. **Убиецът и Изповедникът са във всяка игра**; Лечителят — също; останалите се теглят според броя хора. Знак ★ = вече я има в играта (с промени).' },
    { t: 'table', head: ['Роля', 'Какво може', 'Кога'], widths: [3, 7, 2], rows: [
      ['**The Killer** (Убиецът)', 'Убива по един човек всяка нощ. Има и своя „маниер“ (§4.1). Може да лъже коя е ролята му като всички.', 'Нощ'],
      ['**Confessor** (Изповедникът)', '**Всеки ден научава точната роля на един човек — само за себе си.** Ако каже на селото, става мишена.', 'Ден'],
      ['★ **Healer** (Лечителят)', 'Пази един човек от смърт. Не същия две нощи подред.', 'Нощ'],
      ['★ **Hunter** (Ловецът)', 'Когато умре, застрелва някого.', 'При смърт'],
      ['**Gravedigger** (Гробарят)', 'Научава ролята на всеки мъртъв — тайно. (Важно, защото мъртвите не казват кои са.)', 'Сутрин'],
      ['**Watchman** (Пазачът)', 'Пази някого с тялото си: ако убиецът дойде, умира Пазачът — и **ранява убиеца**: следващата нощ той не може да убие.', 'Нощ'],
      ['**Beggar** (Просякът)', 'Стои пред чужда къща и вижда **кой е влязъл** (но не защо — може да е и Лечителят).', 'Нощ'],
      ['**Tracker** (Следотърсачът)', 'Следи някого и вижда **къде е ходил** тази нощ.', 'Нощ'],
      ['**Innkeeper** (Кръчмарката)', 'Напива някого: тази нощ умението му не действа. Ако напие убиеца — никой не умира.', 'Нощ'],
      ['**Witness** (Свидетелят)', 'Първата нощ е видял силует: получава **три имена — едното е на убиеца**.', 'Веднъж'],
      ['**Herbalist** (Билкарката)', 'Всяка нощ научава кой е нападнат. Има една отвара за живот — може да спаси жертвата веднъж.', 'Нощ'],
      ['**Knight** (Рицарят)', 'Носи броня: преживява първото нападение. Селото научава, че някой е бил нападнат и е оцелял.', 'Пасивно'],
      ['**Blacksmith** (Ковачът)', 'Веднъж на игра кове щит за някого — спасява го от една смърт, без той да знае.', 'Веднъж'],
      ['**Mayor** (Кметът)', 'Може да се разкрие публично — оттам гласът му се брои **двойно**. Но става мишена.', 'Ден'],
      ['**Judge** (Съдията)', 'Веднъж на игра отменя присъда или нарежда тайно гласуване.', 'Веднъж'],
      ['**Bellringer** (Звънарят)', 'Веднъж на игра бие камбаната посред нощ: тази нощ никой не действа — и убиецът не убива.', 'Веднъж'],
      ['**Apprentice** (Чиракът)', 'Когато Изповедникът или Лечителят умре, Чиракът поема ролята.', 'При смърт'],
      ['**Twins** (Близнаците)', 'Двама, които знаят един за друг, че не са убиецът — ядро на доверие.', 'Пасивно'],
      ['**Matchmaker** (Сватовницата)', 'Първата нощ свързва двама: ако единият умре, другият умира от мъка.', 'Веднъж'],
      ['**Elder** (Старейшината)', 'Преживява едно нападение. Но ако селото го обеси, всички губят уменията си.', 'Пасивно'],
      ['**Monk** (Монахът)', 'Под обет за мълчание — не говори, само гласува. Знае се, че Монахът не може да е убиецът — но всеки може да **твърди**, че е Монах.', 'Пасивно'],
      ['★ **Villager** (Селянинът)', 'Без умение. Очи, глас и глас при гласуване.', '—'],
    ] },

    { t: 'h2', v: '4.1 Маниерът на убиеца' },
    { t: 'p', v: 'Тъй като убиецът е един, всяка игра той тегли **маниер** — това го прави различен всеки път. Селото не знае кой маниер е в играта (освен ако домакинът не намекне чрез следите).' },
    { t: 'table', head: ['Маниер', 'Особеност'], widths: [3, 7], rows: [
      ['**The Strangler** (Удушвачът)', 'Класически. Веднъж на игра може да се **маскира**: Изповедникът и Гробарят го виждат като друга роля.'],
      ['**The Poisoner** (Отровителят)', 'Жертвата умира чак **на следващата нощ** — Лечителят трябва да познае кога да я пази.'],
      ['**The Butcher** (Касапинът)', 'Лечителят не може да го спре. Но оставя кървави следи — по-лесни за Следотърсача.'],
      ['**The Shadow** (Сянката)', 'Просякът и Следотърсачът никога не го виждат.'],
      ['**The Preacher** (Проповедникът)', 'Гласовете срещу него се броят наполовина. Но не може да убие Изповедника.'],
      ['**The Framer** (Клеветникът)', 'Веднъж на игра оставя фалшива следа: Просякът/Следотърсачът виждат друг човек на мястото на убийството.'],
    ] },

    // ------------------------------------------------------------------
    { t: 'h1', v: '5. Следите' },
    { t: 'p', v: 'Убиецът е **герой** — с външност, занаят и навици. Сутрин домакинът понякога разказва детайл от местопрестъплението, взет от истинските свойства на убиеца: „На снега — следи от тежки ботуши.“ · „Миризма на дим.“ · „Жертвата държи конец от червен плат.“ Следите стесняват кръга, без да го издават. Колко често има следа зависи от домакина.' },
    { t: 'note', v: 'За целта героите получават етикети (обувки, мирис, цвят на дрехите, ръст, занаят…) — малко попълване в редактора.' },

    // ------------------------------------------------------------------
    { t: 'h1', v: '6. Събития' },
    { t: 'p', v: 'Някои домакини теглят събитие сутрин (Шутът-крал — всеки ден, другите — рядко).' },
    { t: 'table', head: ['Събитие', 'Ефект'], widths: [3, 7], rows: [
      ['**Виелица**', 'Тази нощ никой не излиза: няма нощни действия, но и убиецът не убива.'],
      ['**Пълнолуние**', 'Убиецът е гладен: тази нощ убива двама.'],
      ['**Мъгла**', 'Уменията за информация (Просяк, Следотърсач, Изповедник) днес/тази нощ не дават отговор.'],
      ['**Празник**', 'Днес никой не се беси — но и нощта след него няма убийство.'],
      ['**Лов на вещици**', 'Днес се бесят двамата с най-много гласове.'],
      ['**Чумен знак**', 'Един случаен човек е болен: не може да гласува днес.'],
      ['**Пазарен ден**', 'Допълнителен кръг разговор.'],
    ] },

    // ------------------------------------------------------------------
    { t: 'h1', v: '7. Примерни състави' },
    { t: 'table', head: ['Души', 'Роли'], widths: [1, 9], rows: [
      ['8', 'Убиец, Изповедник, Лечител, Ловец + 4 селяни'],
      ['12', '+ Гробар, Кръчмарка, Просяк, Рицар (4 селяни)'],
      ['16', '+ Следотърсач, Кмет, Пазач, Свидетел (4 селяни)'],
      ['20', '+ Съдия, Билкарка, Близнаци, Звънар (3 селяни)'],
    ] },
    { t: 'p', v: 'Или: Убиец + Изповедник + Лечител винаги, останалите места се теглят случайно от списъка, с проверка за баланс (симулации AI срещу AI — цел: убиецът печели ~40–50%).' },
    { t: 'note', v: 'Защо убиецът има шанс сам срещу 19: всяко денонощие намалява селото с двама (жертва + сгрешена бесилка), а всеки може да лъже за ролята си. При случайно гласуване убиецът би печелил ~28% — ролите на селото вдигат шансовете му за хващане, а маниерът и маскировките ги връщат обратно.' },

    // ------------------------------------------------------------------
    { t: 'h1', v: '8. Какво се сменя спрямо сегашната игра' },
    { t: 'ul', v: [
      '2–3 Качулати → **1 убиец** с маниер.',
      'Инквизиторът (да/не за качулка) → **Изповедникът** (точна роля, всеки ден).',
      'Мъртвите вече **не разкриват** ролята си; добавя се Гробарят.',
      'Размер: 7/9/11 → **8 до 20** души; генерирани обикновени селяни пълнят местата над наличните герои.',
      'Нов: **домакин**, изтеглен за всяка игра, с реплики за всяка фаза; **следи** сутрин; **събития**.',
      'Гласуването е изрично „Кой е убиецът?“ вечер, преди нощта.',
    ] },

    // ------------------------------------------------------------------
    { t: 'h1', v: '9. Предлагам етапи' },
    { t: 'table', head: ['Етап', 'Какво'], widths: [1, 9], rows: [
      ['1', 'Един убиец, Изповедник, скрити роли на мъртвите, вечерно гласуване, 8–20 души, генерирани селяни.'],
      ['2', 'Домакините: петимата, изтегляне за всяка игра, реплики за всяка фаза.'],
      ['3', 'Новите роли (Гробар, Пазач, Просяк, Следотърсач, Кръчмарка, Свидетел, Рицар, Кмет…) и маниерите на убиеца.'],
      ['4', 'Следи и събития; баланс със симулации.'],
      ['5', 'Мултиплейър.'],
    ] },

    { t: 'h1', v: '10. Още въпроси' },
    { t: 'ol', v: [
      'Минимален брой хора — 8 ли?',
      'Маниерите на убиеца — харесват ли ти, или убиецът да е винаги един и същ?',
      'Следите сутрин — да има ли?',
      'Изповедникът — може ли да провери и мъртъв човек, или само живи?',
      'Говоренето — два кръга (вторият само за обвинените) ОК ли е?',
    ] },
  ],
}

// =====================================================================================
// ENGLISH
// =====================================================================================
const en = {
  title: 'Blackhood — One Killer',
  subtitle: `Ideas v2: a medieval village/town, a host, up to 20 people, many roles · for discussion · ${date}`,
  header: 'Blackhood — ideas v2',
  blocks: [
    { t: 'note', v: 'Second version of the ideas, following your decisions: roles only (no teams or factions), **one killer**, **up to 20 people**, no quarters, several hosts — but one is drawn for each game, the roles of the dead are **not revealed**, a role that learns one person\'s exact role every day, the murder at night, the vote in the evening.' },

    { t: 'h1', v: '1. The game in short' },
    { t: 'p', v: 'Up to **20 people** are snowed in in a medieval village (or small town). Among them is **one killer**. Every night the killer murders someone — in the morning the village finds the body. Every evening, before going to bed, the village votes **who the killer is** and hangs one person. If it is the killer, the village wins. If not, night comes again.' },
    { t: 'p', v: 'Everyone else wants the same thing: to catch the killer. But each has **their own role** — a skill, secret information — and nobody knows whom to trust. The dead do not say who they were. Anyone may lie about their role.' },
    { t: 'ul', v: [
      '**One against all** — a clear goal, “who did it?”, like a crime story.',
      '**The roles make the game** — each role is a different way of hunting the truth.',
      '**The host tells the story** — a different one is drawn each game, with their own character and manner.',
    ] },

    { t: 'h1', v: '2. Night and day' },
    { t: 'table', head: ['When', 'What happens'], widths: [2, 8], rows: [
      ['**Night**', 'The killer chooses a victim. Roles with night skills act (Healer, Innkeeper, Beggar, Tracker…). Everyone else sleeps.'],
      ['**Morning**', 'The host announces who was found dead — **without saying their role**. Sometimes they describe a detail of the scene (a clue, see §5). The Gravedigger privately learns the dead person\'s role. If the victim was saved — “nobody died tonight”.'],
      ['**Day**', 'The Confessor learns one person\'s role. The village talks: accusations, defences, claimed roles, shared (or invented) findings.'],
      ['**Evening**', 'Before bed everyone votes: **“Who is the killer?”** The person with the most votes hangs. A tie hangs nobody. The hanged person\'s role is **not told**; if the game goes on, everyone only knows they were not the killer.'],
    ] },
    { t: 'note', v: 'The game opens with a night: the first morning already has a victim.' },

    { t: 'h2', v: 'Who wins' },
    { t: 'ul', v: [
      '**The village** — as soon as the killer dies (hanged, shot by the Hunter…).',
      '**The killer** — if only they and one other person remain, or if the last day passes (the cap grows with the number of people — about 10 days at 20).',
    ] },

    { t: 'h2', v: 'Talking with many people' },
    { t: 'p', v: 'With 20 people two full rounds are long. Proposal: **round one** — everyone says one thing or passes (NPCs pass when they have nothing important); **round two** — only those who were accused, and anyone who wants to answer. The chronicle groups statements so they are easy to read.' },

    { t: 'h1', v: '3. The hosts' },
    { t: 'p', v: 'The host is the storyteller: welcomes you, introduces the people, deals the roles, runs the night, announces the morning, runs the vote and tells the ending. Not a player, cannot be killed and **never lies**. There are five; **one is drawn at random for each game** and introduces themself on arrival. The core rules stay the same — hosts change the tone and one or two small things.' },
    { t: 'table', head: ['Host', 'Character', 'What differs'], widths: [3, 3, 6], rows: [
      ['**The Reeve**', 'Strict, brief, fair', 'Plain rules. A clue every other day.'],
      ['**The Gravedigger**', 'Grim, silent, sees the bodies up close', 'Describes every body in detail → **a clue every morning**. But the hanged get no last word.'],
      ['**The Abbess**', 'Merciful, quiet', 'The accused always gets a last word. Once a game she stops the hanging if the majority is razor-thin.'],
      ['**The Jester-King**', 'Loud, unpredictable', '**An event every day** (§6). The rumours he tells are “they say…” — they may be false, but he does not lie that they are said.'],
      ['**The Witchfinder**', 'Cruel, impatient', 'Nobody may abstain. On a tie **both** hang. Clues are rare.'],
    ] },

    { t: 'h1', v: '4. The roles' },
    { t: 'p', v: 'Roles only — no teams. Everyone but the killer wants to catch the killer. **The Killer and the Confessor are in every game**; so is the Healer; the rest are drawn by the number of people. ★ = already in the game (with changes).' },
    { t: 'table', head: ['Role', 'What they can do', 'When'], widths: [3, 7, 2], rows: [
      ['**The Killer**', 'Murders one person every night. Has a “manner” of their own (§4.1). May lie about their role like everyone.', 'Night'],
      ['**Confessor**', '**Every day learns the exact role of one person — only for themself.** Telling the village makes them a target.', 'Day'],
      ['★ **Healer**', 'Protects one person from death. Not the same twice in a row.', 'Night'],
      ['★ **Hunter**', 'Shoots someone on death.', 'On death'],
      ['**Gravedigger**', 'Learns the role of every dead person — secretly. (Key, since the dead do not say who they were.)', 'Morning'],
      ['**Watchman**', 'Guards someone with their body: if the killer comes, the Watchman dies — and **wounds the killer**: next night the killer cannot kill.', 'Night'],
      ['**Beggar**', 'Sits outside a house and sees **who went in** (not why — it may be the Healer).', 'Night'],
      ['**Tracker**', 'Follows someone and sees **where they went** tonight.', 'Night'],
      ['**Innkeeper**', 'Gets someone drunk: their skill fails tonight. If it is the killer, nobody dies.', 'Night'],
      ['**Witness**', 'Saw a silhouette on the first night: gets **three names — one is the killer\'s**.', 'Once'],
      ['**Herbalist**', 'Learns each night who was attacked. Has one potion of life — can save the victim once.', 'Night'],
      ['**Knight**', 'Wears armour: survives the first attack. The village learns someone was attacked and survived.', 'Passive'],
      ['**Blacksmith**', 'Once a game forges a shield for someone — saves them from one death without them knowing.', 'Once'],
      ['**Mayor**', 'May reveal publicly — from then on their vote counts **double**. But they become a target.', 'Day'],
      ['**Judge**', 'Once a game cancels a verdict or orders a secret ballot.', 'Once'],
      ['**Bellringer**', 'Once a game rings the bell at midnight: nobody acts that night — the killer does not kill.', 'Once'],
      ['**Apprentice**', 'When the Confessor or the Healer dies, the Apprentice takes over the role.', 'On death'],
      ['**Twins**', 'Two who know each other are not the killer — a core of trust.', 'Passive'],
      ['**Matchmaker**', 'On the first night binds two people: if one dies, the other dies of grief.', 'Once'],
      ['**Elder**', 'Survives one attack. But if the village hangs the Elder, everyone loses their skills.', 'Passive'],
      ['**Monk**', 'Under a vow of silence — never speaks, only votes. The Monk is known not to be the killer — but anyone may **claim** to be the Monk.', 'Passive'],
      ['★ **Villager**', 'No skill. Eyes, voice and a vote.', '—'],
    ] },

    { t: 'h2', v: '4.1 The killer\'s manner' },
    { t: 'p', v: 'Since there is only one killer, they draw a **manner** each game — so they differ every time. The village does not know which manner is in play (unless the host hints at it through the clues).' },
    { t: 'table', head: ['Manner', 'Trait'], widths: [3, 7], rows: [
      ['**The Strangler**', 'Classic. Once a game may **disguise**: the Confessor and the Gravedigger see a different role.'],
      ['**The Poisoner**', 'The victim dies only **the following night** — the Healer must guess when to protect.'],
      ['**The Butcher**', 'The Healer cannot stop them. But they leave bloody tracks — easier for the Tracker.'],
      ['**The Shadow**', 'The Beggar and the Tracker never see them.'],
      ['**The Preacher**', 'Votes against them count half. But they cannot kill the Confessor.'],
      ['**The Framer**', 'Once a game leaves a false trail: the Beggar/Tracker see someone else at the murder.'],
    ] },

    { t: 'h1', v: '5. Clues' },
    { t: 'p', v: 'The killer is a **character** — with looks, a trade and habits. In the morning the host sometimes describes a detail of the scene taken from the killer\'s real properties: “Heavy boot prints in the snow.” · “A smell of smoke.” · “The victim clutches a thread of red cloth.” Clues narrow the circle without giving the killer away. How often there is a clue depends on the host.' },
    { t: 'note', v: 'For this, characters get tags (boots, smell, clothing colour, height, trade…) — a little filling-in in the editor.' },

    { t: 'h1', v: '6. Events' },
    { t: 'p', v: 'Some hosts draw an event in the morning (the Jester-King every day, the others rarely).' },
    { t: 'table', head: ['Event', 'Effect'], widths: [3, 7], rows: [
      ['**Blizzard**', 'Nobody goes out tonight: no night actions, and the killer does not kill.'],
      ['**Full moon**', 'The killer is hungry: kills two tonight.'],
      ['**Fog**', 'Information skills (Beggar, Tracker, Confessor) give no answer today/tonight.'],
      ['**Feast**', 'Nobody hangs today — but there is no murder the night after.'],
      ['**Witch hunt**', 'The two with the most votes hang today.'],
      ['**Plague mark**', 'One random person is sick: cannot vote today.'],
      ['**Market day**', 'An extra round of talk.'],
    ] },

    { t: 'h1', v: '7. Example line-ups' },
    { t: 'table', head: ['Souls', 'Roles'], widths: [1, 9], rows: [
      ['8', 'Killer, Confessor, Healer, Hunter + 4 villagers'],
      ['12', '+ Gravedigger, Innkeeper, Beggar, Knight (4 villagers)'],
      ['16', '+ Tracker, Mayor, Watchman, Witness (4 villagers)'],
      ['20', '+ Judge, Herbalist, Twins, Bellringer (3 villagers)'],
    ] },
    { t: 'p', v: 'Or: Killer + Confessor + Healer always, the rest drawn at random from the list, with a balance check (AI-vs-AI simulations — target: the killer wins ~40–50%).' },
    { t: 'note', v: 'Why one killer stands a chance against 19: every day-night cycle removes two (a victim + a wrong hanging), and anyone may lie about their role. With random voting the killer would win ~28% — the village roles raise the chance of catching them, and the manner and disguises bring it back.' },

    { t: 'h1', v: '8. What changes from the current game' },
    { t: 'ul', v: [
      '2–3 Hooded → **1 killer** with a manner.',
      'The Inquisitor (hood yes/no) → **the Confessor** (exact role, every day).',
      'The dead **no longer reveal** their role; the Gravedigger is added.',
      'Size: 7/9/11 → **8 to 20** people; generated villagers fill seats beyond the available characters.',
      'New: a **host** drawn each game, with lines for every phase; morning **clues**; **events**.',
      'The vote is explicitly “Who is the killer?” in the evening, before the night.',
    ] },

    { t: 'h1', v: '9. Proposed stages' },
    { t: 'table', head: ['Stage', 'What'], widths: [1, 9], rows: [
      ['1', 'One killer, the Confessor, hidden roles of the dead, the evening vote, 8–20 people, generated villagers.'],
      ['2', 'The hosts: all five, drawn each game, lines for every phase.'],
      ['3', 'The new roles (Gravedigger, Watchman, Beggar, Tracker, Innkeeper, Witness, Knight, Mayor…) and the killer\'s manners.'],
      ['4', 'Clues and events; balance through simulations.'],
      ['5', 'Multiplayer.'],
    ] },

    { t: 'h1', v: '10. More questions' },
    { t: 'ol', v: [
      'Minimum number of people — 8?',
      'The killer\'s manners — do you like them, or should the killer always be the same?',
      'Morning clues — yes or no?',
      'The Confessor — may they check a dead person too, or only the living?',
      'Talking — two rounds (the second only for the accused) OK?',
    ] },
  ],
}

module.exports = {
  'Blackhood-Ideas-Town-Host-Roles-BG.docx': bg,
  'Blackhood-Ideas-Town-Host-Roles-EN.docx': en,
}
