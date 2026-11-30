namespace Blackhood.Engine.Village;

/// <summary>Every role in the game. Everyone except the Killer wants the Killer dead.</summary>
public enum VillageRole
{
    Villager,
    /// <summary>The one murderer. Kills one person every night.</summary>
    Killer,
    /// <summary>Every day learns the exact role of one living person — only for themself.</summary>
    Confessor,
    /// <summary>Protects one person each night (never the same twice in a row).</summary>
    Healer,
    /// <summary>On death, shoots one person.</summary>
    Hunter,
    /// <summary>Secretly learns the role of everyone who dies.</summary>
    Gravedigger,
    /// <summary>Guards someone with their body: dies instead of them and wounds the Killer.</summary>
    Watchman,
    /// <summary>Sits outside a house at night and sees who went in.</summary>
    Beggar,
    /// <summary>Follows someone at night and sees where they went.</summary>
    Tracker,
    /// <summary>Gets someone drunk: their night skill fails.</summary>
    Innkeeper,
    /// <summary>Knows from the first night three names — one of them is the Killer.</summary>
    Witness,
    /// <summary>Learns each night who is attacked; one potion of life per game.</summary>
    Herbalist,
    /// <summary>Armour: survives the first attack.</summary>
    Knight,
    /// <summary>Once a game forges a shield that saves someone from one death.</summary>
    Blacksmith,
    /// <summary>A real Mayor who claims the office publicly votes double from then on.</summary>
    Mayor,
    /// <summary>Once a game cancels the day's hanging.</summary>
    Judge,
    /// <summary>Once a game rings the bell at midnight: nothing happens that night.</summary>
    Bellringer,
    /// <summary>Takes over the role of the Confessor or the Healer when one of them dies.</summary>
    Apprentice,
    /// <summary>Two Twins know each other.</summary>
    Twin,
    /// <summary>On the first night binds two people: if one dies, the other dies of grief.</summary>
    Matchmaker,
    /// <summary>Survives one attack — but if the village hangs the Elder, every skill is lost.</summary>
    Elder,
    /// <summary>Under a vow of silence: never speaks, only votes.</summary>
    Monk,
}

/// <summary>The Killer's way of killing, drawn each game.</summary>
public enum KillerManner
{
    /// <summary>Once a game appears as a Villager to the Confessor.</summary>
    Strangler,
    /// <summary>The victim dies only the following night (unless protected then).</summary>
    Poisoner,
    /// <summary>The Healer cannot stop them.</summary>
    Butcher,
    /// <summary>Invisible to the Beggar and the Tracker.</summary>
    Shadow,
    /// <summary>Votes against them count half; cannot kill the Confessor.</summary>
    Preacher,
    /// <summary>Once a game leaves a false trail for the Beggar or the Tracker.</summary>
    Framer,
}

public enum HostKind
{
    Reeve,
    Gravedigger,
    Abbess,
    JesterKing,
    Witchfinder,
}

public enum TownEvent
{
    None,
    /// <summary>Nobody goes out tonight: no night actions at all.</summary>
    Blizzard,
    /// <summary>The Killer kills two tonight.</summary>
    FullMoon,
    /// <summary>Information skills fail today and tonight.</summary>
    Fog,
    /// <summary>No hanging today, no murder tonight.</summary>
    Feast,
    /// <summary>The two with the most votes hang today.</summary>
    WitchHunt,
    /// <summary>One random person cannot vote today.</summary>
    PlagueMark,
    /// <summary>An extra round of talk today.</summary>
    MarketDay,
}

public enum Team
{
    Village,
    Killer,
}

public enum VillagePhase
{
    /// <summary>The Killer and the night roles act.</summary>
    Night,
    /// <summary>Morning: the dead are found, the host may give a clue and draw an event; the Confessor acts.</summary>
    Dawn,
    /// <summary>A dying Hunter chooses whom to shoot.</summary>
    HunterShot,
    /// <summary>The village talks.</summary>
    Discussion,
    /// <summary>In the evening everyone votes: who is the Killer?</summary>
    Vote,
    /// <summary>The hanging.</summary>
    Verdict,
    Finished,
}

public enum DeathCause
{
    Killed,
    Poisoned,
    Hanged,
    Shot,
    /// <summary>Died of grief when the person they were bound to died.</summary>
    Grief,
}

public enum StatementKind
{
    Accuse,
    /// <summary>Joins an accusation already made today.</summary>
    Agree,
    Defend,
    /// <summary>"I am the …" — may be a lie.</summary>
    ClaimRole,
    /// <summary>"I know that X is the …" — may be a lie.</summary>
    Reveal,
    /// <summary>"Last night I saw X at Y's door." — may be a lie.</summary>
    Saw,
    Silent,
}

/// <summary>What everyone can see about a person — the material for the host's clues.</summary>
public sealed record Look(string Height, string Cloak, string Feet, string Smell, string Hand)
{
    public static readonly string[] Features = ["Height", "Cloak", "Feet", "Smell", "Hand"];

    public string Get(string feature) => feature switch
    {
        "Height" => Height,
        "Cloak" => Cloak,
        "Feet" => Feet,
        "Smell" => Smell,
        _ => Hand,
    };

    public override string ToString() => $"{Height}, {Cloak}, {Feet}, smells of {Smell}, {Hand}";
}

/// <summary>One night choice of one seat.</summary>
public sealed record NightChoice(int? Target, int? Target2 = null);

public sealed class Villager
{
    public int Seat { get; set; }
    public string Name { get; set; } = "";
    public bool IsHuman { get; set; }
    public TableGuest? Guest { get; set; }
    public Traits Traits { get; set; } = Traits.Average;
    public Look Look { get; set; } = new("tall", "a grey cloak", "heavy boots", "smoke", "right-handed");
    public VillageRole Role { get; set; }
    public bool Alive { get; set; } = true;
    public int? DiedDay { get; set; }
    public DeathCause? DeathCause { get; set; }
    /// <summary>The role this person has publicly claimed (true or not).</summary>
    public VillageRole? ClaimedRole { get; set; }

    // ---- knowledge ----
    /// <summary>How much this (NPC) seat believes each other seat is the Killer.</summary>
    public double[] Suspicion { get; set; } = [];
    /// <summary>Roles this seat knows for certain (Confessor, Gravedigger, Twins…).</summary>
    public Dictionary<int, VillageRole> Known { get; set; } = [];

    // ---- role state ----
    public int? LastHealed { get; set; }
    /// <summary>A once-a-game skill (or the Killer's manner trick) has been used.</summary>
    public bool AbilityUsed { get; set; }
    /// <summary>Knight / Elder armour has already saved them once.</summary>
    public bool ArmourUsed { get; set; }
    /// <summary>Poisoned: dies at the end of this night unless protected that night.</summary>
    public int? PoisonDueNight { get; set; }
    /// <summary>Bound by the Matchmaker to this seat.</summary>
    public int? BoundTo { get; set; }
    /// <summary>Night findings of the Beggar / Tracker: [day, suspect, house].</summary>
    public List<int[]> Leads { get; set; } = [];

    public Team Team => Role == VillageRole.Killer ? Team.Killer : Team.Village;
}

public sealed record Statement(int Day, int Round, int Speaker, StatementKind Kind, int? Target, int? Target2, VillageRole? Role, string Text);

public sealed record VillageEvent(int Day, string Kind, string Text, int? Seat = null, int? Target = null);

public sealed record VillageNote(int Day, int Seat, string Text);

public sealed record DawnReport(int Day, List<int> Dead, List<int> Survived, string? Clue, TownEvent Event);

public sealed record VerdictReport(int Day, Dictionary<int, int> Votes, Dictionary<int, double> Tally, List<int> Hanged, string? Pardon);

public sealed class VillageMatch
{
    public Guid Id { get; set; }
    public int Seed { get; set; }
    public Rng Rng { get; set; } = new();
    public string VillageName { get; set; } = "";
    public bool IntroDone { get; set; }
    public HostKind Host { get; set; }
    public KillerManner Manner { get; set; }
    public int MaxDays { get; set; } = 10;

    public int Day { get; set; } = 1;
    public VillagePhase Phase { get; set; } = VillagePhase.Night;
    public List<Villager> Players { get; set; } = [];

    // ---- night ----
    public Dictionary<int, NightChoice> Night { get; set; } = [];
    public bool HumanNightDone { get; set; }
    /// <summary>A Watchman died guarding: the Killer cannot kill the next night.</summary>
    public bool KillerWounded { get; set; }
    /// <summary>Clue features already given by the host.</summary>
    public List<string> CluesGiven { get; set; } = [];
    /// <summary>The Elder was hanged: every village skill is gone.</summary>
    public bool PowersLost { get; set; }

    // ---- day ----
    /// <summary>Today's event (drawn at dawn; lasts the day and the following night).</summary>
    public TownEvent Event { get; set; }
    public bool ConfessedToday { get; set; }
    public int? SickSeat { get; set; }
    public int Round { get; set; }
    public int Rounds { get; set; } = 2;
    public List<int> SpeakOrder { get; set; } = [];
    public int SpeakIndex { get; set; }
    public List<Statement> Statements { get; set; } = [];
    /// <summary>voter → target (−1 = abstain).</summary>
    public Dictionary<int, int> Votes { get; set; } = [];
    public bool MayorRevealed { get; set; }
    /// <summary>The human Judge asked to cancel today's hanging.</summary>
    public bool JudgeCancel { get; set; }
    public bool AbbessPardonUsed { get; set; }

    public int? PendingHunter { get; set; }
    public VillagePhase AfterHunter { get; set; }

    public DawnReport? LastDawn { get; set; }
    public VerdictReport? LastVerdict { get; set; }
    public List<VillageEvent> Events { get; set; } = [];
    public List<VillageNote> Notes { get; set; } = [];

    /// <summary>A dead human chose to stop watching and skip to the end.</summary>
    public bool FastForward { get; set; }
    public Team? Winner { get; set; }

    public Villager? Human => Players.FirstOrDefault(p => p.IsHuman);
    public IEnumerable<Villager> Living => Players.Where(p => p.Alive);
    public IEnumerable<Statement> Today => Statements.Where(s => s.Day == Day);
    public Villager? Killer => Players.FirstOrDefault(p => p.Role == VillageRole.Killer);
}
