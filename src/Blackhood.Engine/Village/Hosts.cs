namespace Blackhood.Engine.Village;

/// <summary>
/// The storyteller of one game. One is drawn for every village. Hosts never lie and never
/// play; they change the tone and a few small rules.
/// </summary>
public sealed record HostInfo(
    HostKind Kind,
    string Name,
    string Title,
    int Hue,
    string Style,
    string Greeting,
    string RoleNote,
    string NightFalls,
    string NobodyDied,
    string FoundDead,
    string Splintered,
    string VoteCall,
    string NoHanging,
    string Hanged,
    string VillageWins,
    string KillerWins,
    /// <summary>How often a clue is given: every N days (0 = never).</summary>
    int ClueEvery,
    /// <summary>Chance of an event each morning from day 2.</summary>
    double EventChance)
{
    public static readonly IReadOnlyList<HostInfo> All =
    [
        new(HostKind.Reeve, "Aldous Grey", "The Reeve", 35, "Strict, brief and fair. Plain rules.",
            "I am the Reeve of {village}. The pass is closed and one of us is a murderer. We will find them. Listen, speak, and vote with care.",
            "Read it, then burn it. Nobody needs to know.",
            "The bell. Bar your doors. Night {day} over {village}.",
            "Every door still stands. Nobody died tonight.",
            "{name} was found dead this morning.",
            "A door was found splintered — but nobody died.",
            "The sun is going down. Who is the Killer? Vote.",
            "No agreement. Nobody hangs tonight.",
            "{name} hangs.",
            "The Killer is dead. {village} can sleep.",
            "There is nobody left to stop them. The Killer has won.",
            3, 0.10),
        new(HostKind.Gravedigger, "Mother Corvina", "The Gravedigger", 270, "Grim and silent. Studies the bodies closely — clues come often. The hanged get no last word.",
            "I bury the dead of {village}. This winter I will be busy. One of you will make sure of it.",
            "Your part. Do not lose it.",
            "Night {day}. I sharpen my spade.",
            "No work for me this morning.",
            "I have a new guest: {name}. I looked at the body closely.",
            "Someone came for a door last night, and left with nothing.",
            "Choose whom I bury next.",
            "Nobody for the rope. Pity.",
            "{name} goes into the ground.",
            "I buried the Killer myself. Deep.",
            "Too few of you left to dig graves. The Killer won.",
            2, 0.08),
        new(HostKind.Abbess, "Sister Imelda", "The Abbess", 200, "Merciful and quiet. Once a game she stops a hanging when the vote is razor-thin.",
            "Peace be with you, child. I keep the chapel of {village}. Evil walks among us this winter. Let us not answer it with more evil than we must.",
            "May it guide you. Pray before you read it.",
            "Night {day}. I light a candle for each of you.",
            "God kept every soul tonight.",
            "We have lost {name}. Let us pray for them.",
            "Someone was spared tonight. A door is broken, a life is not.",
            "Before you sleep, name the one you fear. Choose carefully.",
            "No one hangs tonight. Mercy is not weakness.",
            "{name} is hanged. May they find peace.",
            "The evil is gone. Ring the bells of {village}.",
            "Darkness has won this winter.",
            3, 0.10),
        new(HostKind.JesterKing, "Old Pip", "The Jester-King", 50, "Loud and unpredictable. An event every single day.",
            "Welcome, welcome to {village}! I am the Jester-King of a kingdom of snow. One of you kills, all of you die, and I tell the jokes!",
            "Your part in my play! Don't read it aloud — or do, it's funnier!",
            "Night {day}! Lights out, knives out!",
            "Nobody died! How boring! Tomorrow, perhaps.",
            "Ha! {name} is dead! Who saw THAT coming? Someone did.",
            "A door in splinters and nobody dead! Somebody owes somebody a drink.",
            "Vote, vote! Who swings tonight?",
            "Nobody? Cowards! The rope is disappointed.",
            "Up goes {name}! Down comes the curtain on them.",
            "The Killer is caught! Bow, everyone!",
            "The Killer takes the last bow. Encore!",
            3, 1.0),
        new(HostKind.Witchfinder, "Matthias Vane", "The Witchfinder", 0, "Cruel and impatient. Nobody may abstain; on a tie, all who are tied hang.",
            "I am the Witchfinder. I was sent to {village} to find your murderer, and I will hang whoever I must to do it.",
            "Your part. Lie to me and you hang.",
            "Night {day}. Sleep, if you can.",
            "Nobody died. Do not think that means you are safe.",
            "{name} is dead. Another failure of yours.",
            "Someone was saved. Luck. It will not last.",
            "Now. Who is the Killer? Nobody abstains.",
            "No hanging. I am disappointed.",
            "{name} hangs. Next.",
            "The Killer is dead. I leave at first light.",
            "You failed. The Killer has won, and I will write that you deserved it.",
            4, 0.10),
    ];

    public static HostInfo Of(HostKind kind) => All.First(h => h.Kind == kind);

    public string Say(string line, VillageMatch m, string? name = null) =>
        line.Replace("{village}", m.VillageName).Replace("{day}", m.Day.ToString()).Replace("{name}", name ?? "");
}

/// <summary>The appearance features the host's clues are built from.</summary>
public static class Looks
{
    public static readonly string[] Heights = ["tall", "short"];
    public static readonly string[] Cloaks = ["a red cloak", "a black cloak", "a grey cloak", "a green cloak"];
    public static readonly string[] Feet = ["heavy boots", "soft shoes", "wooden clogs"];
    public static readonly string[] Smells = ["smoke", "herbs", "wine"];

    public static Look Random(Rng rng) => new(
        rng.Pick(Heights), rng.Pick(Cloaks), rng.Pick(Feet), rng.Pick(Smells),
        rng.Chance(0.3) ? "left-handed" : "right-handed");

    public static string Clue(string feature, Look l) => feature switch
    {
        "Height" => l.Height == "tall"
            ? "The prints in the snow are long-strided. The Killer is tall."
            : "The prints in the snow are short-strided. The Killer is short.",
        "Cloak" => $"A thread of {l.Cloak.Replace("a ", "").Replace(" cloak", "")} wool is caught on the latch. The Killer wears {l.Cloak}.",
        "Feet" => $"In the snow by the door: prints of {l.Feet}.",
        "Smell" => $"The room still smells of {l.Smell}.",
        _ => l.Hand == "left-handed"
            ? "The blow came from the left. The Killer is left-handed."
            : "The blow came from the right. The Killer is right-handed.",
    };
}

/// <summary>Ordinary villagers generated to fill the village when there are not enough written characters.</summary>
public static class Townsfolk
{
    private static readonly string[] First = ["Ada", "Bram", "Cecily", "Dunstan", "Edith", "Fulke", "Gwen", "Hugh", "Isolde", "Jory", "Kit", "Lettice", "Mabel", "Ned", "Odo", "Petra", "Quentin", "Rose", "Simkin", "Tibb", "Ulric", "Wat", "Agatha", "Benedict", "Joan", "Martin"];
    private static readonly string[] Last = ["Baker", "Fletcher", "Thatcher", "Cooper", "Weaver", "Tanner", "Shepherd", "Mason", "Carter", "Chandler", "Brewer", "Fisher", "Potter", "Dyer", "Sawyer"];
    private static readonly (string Trade, string Line, string Accused)[] Trades =
    [
        ("The Baker", "Bread doesn't bake itself. Neither does trust.", "I was at my oven all night. Ask anyone who smelled it."),
        ("The Weaver", "I count threads. I notice when one is out of place.", "You're pulling at the wrong thread."),
        ("The Shepherd", "My sheep know a wolf before I do.", "I'm no wolf. I'm the one who loses lambs to them."),
        ("The Chandler", "I make the candles you'll be burning tonight.", "Me? I light the dark, I don't hide in it."),
        ("The Brewer", "Sit, drink. Everything is easier with ale.", "Too much ale in you, that's what's talking."),
        ("The Thatcher", "I've been on every roof here. I see a lot from up there.", "I see more than you think. Careful."),
        ("The Fisher", "The ice is thick this year. Nobody gets out.", "I was cutting holes in the ice. Go and look."),
        ("The Potter", "Clay remembers every hand that shaped it.", "My hands are covered in clay, not blood."),
        ("The Dyer", "Red dye is hard to wash off. Just so you know.", "Look at my hands — blue, not red."),
        ("The Milkmaid", "Good morning. Is it a good morning?", "I'm up before the sun, I sleep before the moon. When would I kill?"),
        ("The Farrier", "Horses don't lie. People do.", "I shoe horses, I don't stab people."),
        ("The Tinker", "Pots mended, knives sharpened. Not that kind of knife!", "That was a joke! Gods, can nobody here take a joke?"),
    ];
    private static readonly string[] Deaths = ["Tell my mother…", "It was… so cold…", "I knew it… I knew…", "Not like this.", "Who… who will feed them?"];
    private static readonly string[] Lies = ["Rubs the back of their neck", "Smiles a little too quickly", "Looks at the floor before answering", "Fidgets with a button", "Laughs at nothing"];

    public static List<TableGuest> Generate(Rng rng, int count, ISet<string> usedNames)
    {
        var list = new List<TableGuest>();
        for (var i = 0; i < count; i++)
        {
            string name;
            var guard = 0;
            do name = $"{rng.Pick(First)} {rng.Pick(Last)}"; while (usedNames.Contains(name) && ++guard < 50);
            usedNames.Add(name);
            var t = rng.Pick(Trades);
            int R() => 1 + rng.Next(5);
            list.Add(new TableGuest($"T{i:00}", name, t.Trade, rng.Next(360), false,
                new Traits(R(), R(), R(), R(), R(), R(), R(), R(), R(), R(), R(), R(), R()),
                [new Tell(TellState.Lying, rng.Pick(Lies), rng.Chance(0.3))],
                t.Line, null, name + ".", t.Line, rng.Pick(Deaths), "", t.Accused));
        }
        return list;
    }
}
