// The whole game in one document: concept + complete rules. Bulgarian and English.
// Keep in sync with src/Blackhood.Engine/Village (VillageRules, Hosts, VillageGame).

const date = '30 Nov 2026'
const dateBg = '30.11.2026'

// =====================================================================================
// БЪЛГАРСКИ
// =====================================================================================
const bg = {
  title: 'Blackhood',
  subtitle: `Концепция и правила · v2.0 — един убиец · ${dateBg}`,
  header: 'Blackhood — концепция и правила',
  blocks: [
    { t: 'h1', v: 'Част I. Концепция' },
    { t: 'h2', v: '1. Играта с едно изречение' },
    { t: 'p', v: '**Blackhood** е средновековна криминална игра в браузъра: до 20 души, затворени от снега в едно село, и **един убиец** сред тях. Всяка нощ някой умира. Всяка вечер, преди лягане, селото гласува кой е убиецът — и бесят някого.' },
    { t: 'h2', v: '2. Светът' },
    { t: 'p', v: 'Зима. Проходът към селото се затваря зад теб и ще се отвори чак при размразяването. Ти си новодошъл. Селото (Blackmoor, Ashford Hollow, Wolfsbane, Hollowmere, Thornwick…) има 8 до 20 души: написаните герои от редактора, а ако не стигат — обикновени селяни (пекар, тъкачка, овчар…). Всеки има роля, умение и тайна. Само един е убиец.' },
    { t: 'p', v: 'Историята се разказва от **домакин** — за всяка игра се пада един от петима, всеки със свой характер.' },
    { t: 'h2', v: '3. Стълбове на дизайна' },
    { t: 'ul', v: [
      '**Един срещу всички.** Ясна цел: „кой го направи?“ — като криминален роман.',
      '**Само роли, без отбори.** Всички освен убиеца искат едно и също; всеки търси истината по свой начин.',
      '**Мъртвите мълчат.** Ролята на мъртвите не се разкрива — всеки може да лъже коя е ролята му.',
      '**Различна всяка игра:** различен домакин, различен „маниер“ на убиеца, случайно тесте роли, събития и следи.',
      '**Героите са хора:** характер (умения и подбуди 1–5), реплики, издайнически жестове.',
    ] },
    { t: 'h2', v: '4. Какво преживява играчът' },
    { t: 'ol', v: [
      '**Меню** — избираш размер: 8, 12, 16 или 20 души.',
      '**Пристигане** — заснеженият път → домакинът се представя → до шестима селяни излизат с първа реплика и външност (останалите ще срещнеш на площада).',
      '**Ролята** — бележка под вратата: коя си роля и какво умееш; ако си убиецът — и твоят маниер.',
      '**Нощ → сутрин → площад → вечерно гласуване → нощ…** докато убиецът не умре, не останат двама или не дойде размразяването.',
      '**Краят** — всички роли и маниерът на убиеца се разкриват.',
    ] },
    { t: 'table', head: ['Режим', 'Състояние'], widths: [3, 7], rows: [
      ['Singleplayer', 'Готов: ти срещу 7–19 NPC селяни.'],
      ['Host a village / Join a village', 'Мултиплейър — бутоните са в менюто, предстои.'],
    ] },

    { t: 'h1', v: 'Част II. Правила' },
    { t: 'h2', v: '5. Размер, тесте и размразяване' },
    { t: 'table', head: ['Души', 'Размразяване (последен ден)', 'Обикновени селяни'], widths: [2, 4, 3], rows: [
      ['8', 'след ден 3', '4'], ['12', 'след ден 4', '4'], ['16', 'след ден 5', '4'], ['20', 'след ден 5', '3'],
    ] },
    { t: 'p', v: 'Във всяко село има **Убиец, Изповедник, Лечител и Ловец**. Останалите места се теглят случайно от списъка с роли (Близнаците идват по двама). Всяка уникална роля се среща най-много веднъж.' },

    { t: 'h2', v: '6. Кой печели' },
    { t: 'ul', v: [
      '**Селото** — щом убиецът умре: обесен, застрелян от Ловеца или от мъка (Сватовницата).',
      '**Убиецът** — ако останат живи само двама (той и още един) или ако дойде размразяването: на сутринта след последния ден проходът се отваря и убиецът избягва.',
    ] },

    { t: 'h2', v: '7. Денонощието' },
    { t: 'table', head: ['Кога', 'Какво става'], widths: [2, 8], rows: [
      ['**Нощ**', 'Убиецът избира жертва (при пълнолуние — две). Нощните роли действат. Играта започва с нощ.'],
      ['**Сутрин**', 'Домакинът обявява мъртвите — **без роли** — и кой е бил нападнат и оцелял. Понякога дава **следа** за убиеца и тегли **събитие** за деня. Изповедникът научава ролята на един жив човек.'],
      ['**Площадът**', 'Първи кръг: говори всеки жив по ред. Последен кръг: само обвинените днес (и ти). В пазарен ден има един кръг повече. Монахът мълчи.'],
      ['**Вечер**', 'Всеки жив гласува „Кой е убиецът?“ или се въздържа. Най-много гласове → бесилка; при равенство никой. Ролята на обесения не се казва — ако играта продължава, той не е бил убиецът.'],
    ] },

    { t: 'h2', v: '8. Изказванията на площада' },
    { t: 'table', head: ['Изказване', 'Значение'], widths: [3, 7], rows: [
      ['**Accuse**', '„Обвинявам X.“'],
      ['**Agree**', 'Присъединяваш се към обвинение, отправено днес.'],
      ['**Defend**', '„X не е убиец.“'],
      ['**Claim a role**', '„Аз съм …“ — всяка роля освен убиец. Може да е лъжа. Истинският Кмет, който се обяви, гласува двойно от тук нататък.'],
      ['**Reveal**', '„Аз съм Изповедникът. X ми се изповяда: той е … (или: той е убиецът!)“. Може да е лъжа.'],
      ['**Saw**', '„Снощи видях X пред вратата на Y.“ Може да е лъжа.'],
      ['**Keep quiet**', 'Мълчиш.'],
    ] },
    { t: 'p', v: 'Обвиненият NPC отговаря веднъж на ден. Лъжещ убиец понякога се издава с жест (в хрониката); хитрите герои понякога правят жеста нарочно.' },

    { t: 'h2', v: '9. Ролите' },
    { t: 'table', head: ['Роля', 'Умение'], widths: [3, 8], rows: [
      ['**Killer** (Убиецът)', 'Всяка нощ убива един. Има маниер (§10). Ранен от Пазача — следващата нощ не убива.'],
      ['**Confessor** (Изповедникът)', 'Всяка сутрин научава точната роля на един жив човек — само за себе си. (Не действа в мъгла.)'],
      ['**Healer** (Лечителят)', 'Всяка нощ пази един човек (може и себе си), не същия две нощи подред. Спира и отровата в нощта, в която действа.'],
      ['**Hunter** (Ловецът)', 'Когато умре по какъвто и да е начин — застрелва някого.'],
      ['**Gravedigger** (Гробарят)', 'Научава истинската роля на всеки, който умре.'],
      ['**Watchman** (Пазачът)', 'Пази чужда врата с тялото си: ако убиецът дойде, умира Пазачът вместо пазения, а убиецът е ранен.'],
      ['**Beggar** (Просякът)', 'Стои пред чужда къща и вижда всички, които са влезли (убиец, лечител, пазач, кръчмарка, ковач, билкарка).'],
      ['**Tracker** (Следотърсачът)', 'Следи някого и вижда в чии къщи е ходил.'],
      ['**Innkeeper** (Кръчмарката)', 'Напива някого: умението му тази нощ не действа. Напит убиец не убива.'],
      ['**Witness** (Свидетелят)', 'От първата нощ знае три имена — едното е на убиеца.'],
      ['**Herbalist** (Билкарката)', 'Всяка нощ научава кой е нападнат; веднъж на игра отварата ѝ спасява жертвата.'],
      ['**Knight** (Рицарят)', 'Бронята го спасява от първото нападение; селото научава, че е нападнат и е оцелял.'],
      ['**Blacksmith** (Ковачът)', 'Веднъж на игра кове щит, който спасява някого от една смърт.'],
      ['**Mayor** (Кметът)', 'Ако се обяви на площада — гласът му се брои двойно.'],
      ['**Judge** (Съдията)', 'Веднъж на игра отменя бесилката за деня.'],
      ['**Bellringer** (Звънарят)', 'Веднъж на игра бие камбаната: тази нощ никой не действа (и убиецът не убива).'],
      ['**Apprentice** (Чиракът)', 'Поема ролята на Изповедника или Лечителя, когато някой от тях умре.'],
      ['**Twin** (Близнак)', 'Двама близнаци знаят един за друг.'],
      ['**Matchmaker** (Сватовницата)', 'Първата нощ свързва двама: ако единият умре, другият умира от мъка.'],
      ['**Elder** (Старейшината)', 'Преживява едно нападение. Ако селото го обеси — всички губят уменията си.'],
      ['**Monk** (Монахът)', 'Обет за мълчание: само гласува.'],
      ['**Villager** (Селянин)', 'Без умение.'],
    ] },

    { t: 'h2', v: '10. Маниерът на убиеца' },
    { t: 'table', head: ['Маниер', 'Особеност'], widths: [3, 8], rows: [
      ['**Strangler**', 'Веднъж Изповедникът го вижда като обикновен селянин.'],
      ['**Poisoner**', 'Жертвата умира чак следващата нощ — освен ако някой я опази в нея.'],
      ['**Butcher**', 'Лечителят не може да го спре.'],
      ['**Shadow**', 'Просякът и Следотърсачът никога не го виждат.'],
      ['**Preacher**', 'Гласовете срещу него се броят наполовина; не може да убие Изповедника.'],
      ['**Framer**', 'Веднъж Просякът/Следотърсачът виждат друг на негово място.'],
    ] },

    { t: 'h2', v: '11. Нощта по ред' },
    { t: 'ol', v: [
      'Сватовницата връзва двамата (първата нощ).',
      'Камбаната (ако е била бита) или виелица → нищо друго не се случва.',
      'Кръчмарката напива някого.',
      'Убиецът напада. Защитата се проверява по ред: Пазач (умира вместо пазения) → Лечител → щит на Ковача → отвара на Билкарката → броня на Рицаря/Старейшината → отрова (смърт следващата нощ) → смърт.',
      'Информация: Билкарката научава нападнатите; Просякът и Следотърсачът (не и в мъгла).',
      'Отровените от миналата нощ умират, ако не са опазени.',
      'При всяка смърт: Гробарят научава ролята; Чиракът поема роля; свързаният умира от мъка; Ловецът стреля.',
    ] },

    { t: 'h2', v: '12. Домакините' },
    { t: 'table', head: ['Домакин', 'Характер', 'Различия'], widths: [3, 3, 6], rows: [
      ['**The Reeve**', 'Строг, кратък', 'Следа на всяка 3-та сутрин след убийство; събитие ~10%.'],
      ['**The Gravedigger**', 'Мрачен', 'Следа на всяка 2-ра сутрин; обесените нямат последна дума.'],
      ['**The Abbess**', 'Милостива', 'Веднъж на игра спира бесилката, ако разликата между първия и втория е до 1 глас.'],
      ['**The Jester-King**', 'Хаос', 'Събитие **всяка** сутрин.'],
      ['**The Witchfinder**', 'Жесток', 'Без въздържане; при равенство на двама — бесят се и двамата; следи рядко (всяка 4-та).'],
    ] },

    { t: 'h2', v: '13. Следите' },
    { t: 'p', v: 'Всеки човек има видима външност: ръст (висок/нисък), наметало (червено, черно, сиво, зелено), обувки (тежки ботуши, меки обувки, дървени налъми), мирис (дим, билки, вино) и ръка (левак/десняк). Следата идва само сутрин след убийство от убиеца и описва **истинска** черта на убиеца — по една черта на път. Външността се вижда с бутона „Show looks“.' },

    { t: 'h2', v: '14. Събитията' },
    { t: 'table', head: ['Събитие', 'Ефект'], widths: [3, 8], rows: [
      ['**Blizzard**', 'Тази нощ никой не излиза — нито убиецът.'],
      ['**Full moon**', 'Тази нощ убиецът убива двама.'],
      ['**Fog**', 'Изповедникът (днес), Просякът и Следотърсачът (нощес) не научават нищо.'],
      ['**Feast day**', 'Днес няма бесилка, нощес няма убийство.'],
      ['**Witch hunt**', 'Днес се бесят двамата с най-много гласове.'],
      ['**Plague mark**', 'Един случаен човек не гласува днес.'],
      ['**Market day**', 'Още един кръг разговор.'],
    ] },

    { t: 'h2', v: '15. Кой какво знае' },
    { t: 'table', head: ['Информация', 'Кой'], widths: [5, 5], rows: [
      ['Твоята роля', 'Само ти'],
      ['Ролята на мъртвите', 'Само Гробарят (и всички — в края)'],
      ['Резултат от изповед', 'Само Изповедникът'],
      ['Кой е нападнат нощем', 'Билкарката; всички научават само за оцелелите'],
      ['Кой е влизал къде', 'Просякът / Следотърсачът'],
      ['Близнаците', 'Един за друг'],
      ['Свързаните от Сватовницата', 'Двамата свързани'],
      ['Изказвания, обявени роли, гласове, следи', 'Всички'],
    ] },

    { t: 'h1', v: 'Част III. Как мислят селяните' },
    { t: 'p', v: 'Всеки NPC пази собствено подозрение към всеки друг и го променя само според това, което може да знае: обвинения (според доверието към говорещия), защити, обявени роли и противоречия с това, което знае със сигурност, „Изповедници“ (двама „Изповедници“ — единият лъже), нощни находки, следи, кой е убит, след като е посочил някого, и жестове. Убиецът се държи като обикновен селянин — говори и гласува като тях — и лъже, когато го притиснат: обявява се за Изповедник, казва, че е видял обвинителя си, или твърди, че е обикновен селянин.' },
    { t: 'p', v: 'Баланс (500 игри само с NPC на размер): убиецът печели **≈43% при 8**, **≈39% при 12**, **≈42% при 16**, **≈45% при 20** души.' },
  ],
}

// =====================================================================================
// ENGLISH
// =====================================================================================
const en = {
  title: 'Blackhood',
  subtitle: `Concept and rules · v2.0 — one killer · ${date}`,
  header: 'Blackhood — concept and rules',
  blocks: [
    { t: 'h1', v: 'Part I. Concept' },
    { t: 'h2', v: '1. The game in one sentence' },
    { t: 'p', v: '**Blackhood** is a medieval murder mystery in the browser: up to 20 people snowed in in one village, and **one killer** among them. Every night someone dies. Every evening, before bed, the village votes who the killer is — and hangs someone.' },
    { t: 'h2', v: '2. The world' },
    { t: 'p', v: 'Winter. The pass closes behind you and will open only with the thaw. You are the newcomer. The village (Blackmoor, Ashford Hollow, Wolfsbane, Hollowmere, Thornwick…) has 8 to 20 souls: the written characters from the editor and, if there are not enough, ordinary townsfolk (a baker, a weaver, a shepherd…). Everyone has a role, a skill and a secret. Only one is the killer.' },
    { t: 'p', v: 'The story is told by a **host** — one of five is drawn for every game, each with their own character.' },
    { t: 'h2', v: '3. Design pillars' },
    { t: 'ul', v: [
      '**One against all.** A clear goal: “who did it?” — like a crime novel.',
      '**Roles only, no teams.** Everyone but the killer wants the same thing; each hunts the truth in their own way.',
      '**The dead stay silent.** The roles of the dead are not revealed — anyone may lie about their role.',
      '**Different every game:** a different host, a different killer “manner”, a random deck of roles, events and clues.',
      '**Characters are people:** a temper (skills and drives 1–5), lines, tells.',
    ] },
    { t: 'h2', v: '4. What the player goes through' },
    { t: 'ol', v: [
      '**Menu** — choose the size: 8, 12, 16 or 20 people.',
      '**Arrival** — the snowy road → the host introduces themself → up to six villagers step forward with a first line and their looks (the rest you meet in the square).',
      '**The role** — a note under your door: your role and skill; if you are the killer, your manner too.',
      '**Night → morning → square → evening vote → night…** until the killer dies, only two remain, or the thaw comes.',
      '**The end** — every role and the killer\'s manner are revealed.',
    ] },
    { t: 'table', head: ['Mode', 'State'], widths: [3, 7], rows: [
      ['Singleplayer', 'Ready: you against 7–19 NPC villagers.'],
      ['Host a village / Join a village', 'Multiplayer — the buttons are in the menu, coming later.'],
    ] },

    { t: 'h1', v: 'Part II. Rules' },
    { t: 'h2', v: '5. Size, deck and the thaw' },
    { t: 'table', head: ['Souls', 'Thaw (last day)', 'Plain villagers'], widths: [2, 4, 3], rows: [
      ['8', 'after day 3', '4'], ['12', 'after day 4', '4'], ['16', 'after day 5', '4'], ['20', 'after day 5', '3'],
    ] },
    { t: 'p', v: 'Every village has **the Killer, the Confessor, the Healer and the Hunter**. The other seats are drawn at random from the role list (Twins come in pairs). Each unique role appears at most once.' },

    { t: 'h2', v: '6. Who wins' },
    { t: 'ul', v: [
      '**The village** — as soon as the killer dies: hanged, shot by the Hunter, or of grief (Matchmaker).',
      '**The killer** — if only two people are left alive (the killer and one other), or when the thaw comes: on the morning after the last day the pass opens and the killer escapes.',
    ] },

    { t: 'h2', v: '7. Night and day' },
    { t: 'table', head: ['When', 'What happens'], widths: [2, 8], rows: [
      ['**Night**', 'The killer chooses a victim (two on a full moon). Night roles act. The game opens with a night.'],
      ['**Morning**', 'The host announces the dead — **without roles** — and who was attacked and survived. Sometimes a **clue** about the killer and an **event** for the day. The Confessor learns one living person\'s role.'],
      ['**The square**', 'First round: everyone alive speaks in turn. Last round: only those accused today (and you). Market day adds a round. The Monk stays silent.'],
      ['**Evening**', 'Everyone alive votes “Who is the killer?” or abstains. Most votes → the gallows; a tie hangs nobody. The hanged person\'s role is not told — if the game goes on, they were not the killer.'],
    ] },

    { t: 'h2', v: '8. Statements in the square' },
    { t: 'table', head: ['Statement', 'Meaning'], widths: [3, 7], rows: [
      ['**Accuse**', '“I accuse X.”'],
      ['**Agree**', 'Join an accusation made today.'],
      ['**Defend**', '“X is no killer.”'],
      ['**Claim a role**', '“I am …” — any role but the killer. May be a lie. A real Mayor who claims the office votes double from then on.'],
      ['**Reveal**', '“I am the Confessor. X confessed to me: they are … (or: they are the killer!)”. May be a lie.'],
      ['**Saw**', '“Last night I saw X at Y\'s door.” May be a lie.'],
      ['**Keep quiet**', 'Say nothing.'],
    ] },
    { t: 'p', v: 'An accused NPC answers once a day. A lying killer sometimes gives themself away with a gesture (in the chronicle); cunning characters sometimes make the gesture on purpose.' },

    { t: 'h2', v: '9. The roles' },
    { t: 'table', head: ['Role', 'Skill'], widths: [3, 8], rows: [
      ['**Killer**', 'Kills one person every night. Has a manner (§10). Wounded by the Watchman — cannot kill the next night.'],
      ['**Confessor**', 'Every morning learns the exact role of one living person — only for themself. (Not in fog.)'],
      ['**Healer**', 'Protects one person each night (self included), never the same twice in a row. Also stops poison on the night they protect.'],
      ['**Hunter**', 'When they die, in any way — shoots someone.'],
      ['**Gravedigger**', 'Learns the true role of everyone who dies.'],
      ['**Watchman**', 'Guards a door with their body: if the killer comes, the Watchman dies instead and the killer is wounded.'],
      ['**Beggar**', 'Sits outside a house and sees everyone who went in (killer, healer, watchman, innkeeper, blacksmith, herbalist).'],
      ['**Tracker**', 'Follows someone and sees whose houses they visited.'],
      ['**Innkeeper**', 'Gets someone drunk: their skill fails tonight. A drunk killer does not kill.'],
      ['**Witness**', 'Knows from the first night three names — one is the killer\'s.'],
      ['**Herbalist**', 'Learns each night who is attacked; once a game her potion saves the victim.'],
      ['**Knight**', 'Armour saves them from the first attack; the village learns they were attacked and survived.'],
      ['**Blacksmith**', 'Once a game forges a shield that saves someone from one death.'],
      ['**Mayor**', 'Claiming the office in the square makes their vote count double.'],
      ['**Judge**', 'Once a game cancels the day\'s hanging.'],
      ['**Bellringer**', 'Once a game rings the bell: nobody acts that night (the killer does not kill).'],
      ['**Apprentice**', 'Takes over the role of the Confessor or the Healer when one of them dies.'],
      ['**Twin**', 'Two twins know each other.'],
      ['**Matchmaker**', 'On the first night binds two people: if one dies, the other dies of grief.'],
      ['**Elder**', 'Survives one attack. If the village hangs the Elder, everyone loses their skills.'],
      ['**Monk**', 'Vow of silence: only votes.'],
      ['**Villager**', 'No skill.'],
    ] },

    { t: 'h2', v: '10. The killer\'s manner' },
    { t: 'table', head: ['Manner', 'Trait'], widths: [3, 8], rows: [
      ['**Strangler**', 'Once, the Confessor sees them as a plain Villager.'],
      ['**Poisoner**', 'The victim dies only the following night — unless someone protects them that night.'],
      ['**Butcher**', 'The Healer cannot stop them.'],
      ['**Shadow**', 'The Beggar and the Tracker never see them.'],
      ['**Preacher**', 'Votes against them count half; cannot kill the Confessor.'],
      ['**Framer**', 'Once, the Beggar/Tracker see someone else in their place.'],
    ] },

    { t: 'h2', v: '11. The night, in order' },
    { t: 'ol', v: [
      'The Matchmaker binds the two (first night).',
      'The bell (if rung) or a blizzard → nothing else happens.',
      'The Innkeeper gets someone drunk.',
      'The killer attacks. Protection is checked in order: Watchman (dies in place of the guarded) → Healer → Blacksmith\'s shield → Herbalist\'s potion → Knight/Elder armour → poison (death the next night) → death.',
      'Information: the Herbalist learns who was attacked; the Beggar and the Tracker (not in fog).',
      'Those poisoned last night die unless protected.',
      'On every death: the Gravedigger learns the role; the Apprentice takes over; a bound partner dies of grief; the Hunter shoots.',
    ] },

    { t: 'h2', v: '12. The hosts' },
    { t: 'table', head: ['Host', 'Character', 'Differences'], widths: [3, 3, 6], rows: [
      ['**The Reeve**', 'Strict, brief', 'A clue every 3rd morning after a murder; events ~10%.'],
      ['**The Gravedigger**', 'Grim', 'A clue every 2nd morning; the hanged get no last word.'],
      ['**The Abbess**', 'Merciful', 'Once a game stops the hanging if the top two are within 1 vote.'],
      ['**The Jester-King**', 'Chaos', 'An event **every** morning.'],
      ['**The Witchfinder**', 'Cruel', 'No abstaining; a two-way tie hangs both; clues rarely (every 4th).'],
    ] },

    { t: 'h2', v: '13. Clues' },
    { t: 'p', v: 'Everyone has visible looks: height (tall/short), cloak (red, black, grey, green), footwear (heavy boots, soft shoes, wooden clogs), smell (smoke, herbs, wine) and hand (left-/right-handed). A clue comes only on a morning after a murder by the killer and describes a **true** feature of the killer — one feature at a time. Looks are shown with the “Show looks” button.' },

    { t: 'h2', v: '14. Events' },
    { t: 'table', head: ['Event', 'Effect'], widths: [3, 8], rows: [
      ['**Blizzard**', 'Nobody goes out tonight — not even the killer.'],
      ['**Full moon**', 'The killer kills two tonight.'],
      ['**Fog**', 'The Confessor (today), the Beggar and the Tracker (tonight) learn nothing.'],
      ['**Feast day**', 'No hanging today, no murder tonight.'],
      ['**Witch hunt**', 'The two with the most votes hang today.'],
      ['**Plague mark**', 'One random person cannot vote today.'],
      ['**Market day**', 'One more round of talk.'],
    ] },

    { t: 'h2', v: '15. Who knows what' },
    { t: 'table', head: ['Information', 'Who'], widths: [5, 5], rows: [
      ['Your role', 'Only you'],
      ['The role of the dead', 'Only the Gravedigger (everyone at the end)'],
      ['A confession', 'Only the Confessor'],
      ['Who is attacked at night', 'The Herbalist; everyone learns only about survivors'],
      ['Who went where', 'The Beggar / the Tracker'],
      ['The Twins', 'Each other'],
      ['The Matchmaker\'s pair', 'The two who are bound'],
      ['Statements, claims, votes, clues', 'Everyone'],
    ] },

    { t: 'h1', v: 'Part III. How the villagers think' },
    { t: 'p', v: 'Every NPC keeps its own suspicion of everyone else and changes it only by what it could know: accusations (weighted by trust in the speaker), defences, claimed roles and contradictions with what it knows for certain, “Confessors” (two Confessors — one lies), night findings, clues, who was killed after pointing at someone, and tells. The killer behaves like an ordinary villager — talks and votes like them — and lies when cornered: claims to be the Confessor, says they saw their accuser, or swears they are a plain villager.' },
    { t: 'p', v: 'Balance (500 NPC-only games per size): the killer wins **≈43% at 8**, **≈39% at 12**, **≈42% at 16**, **≈45% at 20** people.' },
  ],
}

module.exports = {
  'Blackhood-Concept-and-Rules-BG.docx': bg,
  'Blackhood-Concept-and-Rules-EN.docx': en,
}
