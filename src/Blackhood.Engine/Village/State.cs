namespace Blackhood.Engine.Village;

public enum VillageRole
{
    Villager,
    /// <summary>The killers in black hoods — the "mafia".</summary>
    Hooded,
    /// <summary>Protects one person each night (the "doctor").</summary>
    Healer,
    /// <summary>Learns each night whether one person wears the hood (the "detective").</summary>
    Inquisitor,
    /// <summary>When the Hunter dies, they take one person with them.</summary>
    Hunter,
}

public enum Team
{
    Village,
    Hooded,
}

public enum VillagePhase
{
    /// <summary>Night actions: the Hooded kill, the Healer protects, the Inquisitor investigates.</summary>
    Night,
    /// <summary>Morning: the village finds out who died.</summary>
    Dawn,
    /// <summary>A dying Hunter chooses whom to shoot.</summary>
    HunterShot,
    /// <summary>The village talks: accusations, defences, claims.</summary>
    Discussion,
    /// <summary>Everyone votes whom to hang.</summary>
    Vote,
    /// <summary>The result of the vote, and the hanging.</summary>
    Verdict,
    Finished,
}

public enum DeathCause
{
    Killed,
    Hanged,
    Shot,
}

public enum StatementKind
{
    Accuse,
    /// <summary>Joins someone else's accusation.</summary>
    Agree,
    Defend,
    /// <summary>"I am the …" — may be a lie.</summary>
    ClaimRole,
    /// <summary>"I am the Inquisitor, and X is (not) Hooded" — may be a lie.</summary>
    Investigation,
    Silent,
}

public sealed class Villager
{
    public int Seat { get; set; }
    public string Name { get; set; } = "";
    public bool IsHuman { get; set; }
    public TableGuest? Guest { get; set; }
    public Traits Traits { get; set; } = Traits.Average;
    public VillageRole Role { get; set; }
    public bool Alive { get; set; } = true;
    public int? DiedDay { get; set; }
    public DeathCause? DeathCause { get; set; }
    /// <summary>The role this player has publicly claimed (true or not).</summary>
    public VillageRole? ClaimedRole { get; set; }

    // ---- knowledge ----
    /// <summary>Suspicion per seat (NPC AI).</summary>
    public double[] Suspicion { get; set; } = [];
    /// <summary>Inquisitor results: seat → is Hooded.</summary>
    public Dictionary<int, bool> Checked { get; set; } = [];
    /// <summary>Healer: who was protected last night (cannot be the same twice in a row).</summary>
    public int? LastHealed { get; set; }

    public Team Team => Role == VillageRole.Hooded ? Team.Hooded : Team.Village;
}

public sealed record Statement(int Day, int Round, int Speaker, StatementKind Kind, int? Target, VillageRole? Role, bool? Hooded, string Text);

public sealed record VillageEvent(int Day, string Kind, string Text, int? Seat = null, int? Target = null);

public sealed record VillageNote(int Day, int Seat, string Text);

public sealed record DawnReport(int Day, int? Victim, bool Saved);

public sealed record VerdictReport(int Day, Dictionary<int, int> Votes, int? Hanged);

public sealed class VillageMatch
{
    public Guid Id { get; set; }
    public int Seed { get; set; }
    public Rng Rng { get; set; } = new();
    public string VillageName { get; set; } = "";
    public bool IntroDone { get; set; }

    public int Day { get; set; } = 1;
    public VillagePhase Phase { get; set; } = VillagePhase.Night;
    public List<Villager> Players { get; set; } = [];

    // night
    public int? KillTarget { get; set; }
    public int? HealTarget { get; set; }
    public int? InvestigateTarget { get; set; }
    public bool HumanNightDone { get; set; }

    // day
    public int Round { get; set; }
    public List<int> SpeakOrder { get; set; } = [];
    public int SpeakIndex { get; set; }
    public List<Statement> Statements { get; set; } = [];
    /// <summary>voter → target (−1 = abstain).</summary>
    public Dictionary<int, int> Votes { get; set; } = [];

    /// <summary>A dead Hunter waiting to shoot; the phase to return to afterwards.</summary>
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
}
