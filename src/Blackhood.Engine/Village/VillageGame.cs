namespace Blackhood.Engine.Village;

public sealed class VillageRuleException(string message) : Exception(message);

/// <summary>All the numbers of a village in one place.</summary>
public static class VillageRules
{
    public const int DiscussionRounds = 2;
    /// <summary>If the village has not settled it by then, the Hooded have won (the snow never melts).</summary>
    public const int MaxDays = 12;
    public static readonly int[] Sizes = [7, 9, 11];

    public static readonly string[] VillageNames = ["Blackmoor", "Ashford Hollow", "Wolfsbane", "Grimsby Marsh", "Cinderfold", "Ravenscar"];

    public static List<VillageRole> Roles(int players)
    {
        var roles = new List<VillageRole>();
        var hooded = players >= 11 ? 3 : 2;
        for (var i = 0; i < hooded; i++) roles.Add(VillageRole.Hooded);
        roles.Add(VillageRole.Healer);
        roles.Add(VillageRole.Inquisitor);
        if (players >= 9) roles.Add(VillageRole.Hunter);
        while (roles.Count < players) roles.Add(VillageRole.Villager);
        return roles;
    }

    public static bool HasNightAction(VillageRole r) => r is VillageRole.Hooded or VillageRole.Healer or VillageRole.Inquisitor;

    public static string Name(VillageRole r) => r switch
    {
        VillageRole.Hooded => "one of the Hooded",
        VillageRole.Healer => "the Healer",
        VillageRole.Inquisitor => "the Inquisitor",
        VillageRole.Hunter => "the Hunter",
        _ => "a Villager",
    };

    public static string Title(VillageRole r) => r switch
    {
        VillageRole.Hooded => "Hooded",
        VillageRole.Healer => "Healer",
        VillageRole.Inquisitor => "Inquisitor",
        VillageRole.Hunter => "Hunter",
        _ => "Villager",
    };
}

/// <summary>
/// Blackhood — a medieval Mafia game in a snowed-in village. Nights belong to the Hooded,
/// the Healer and the Inquisitor; days to talk, suspicion and the gallows. NPC seats are
/// played by <see cref="VillageAi"/>; the human seat waits for actions. A match without a
/// human plays itself to the end (used by the simulator).
/// </summary>
public static class VillageGame
{
    // =====================================================================================
    // setup
    // =====================================================================================

    public static VillageMatch Create(string? humanName, int seed, IReadOnlyList<TableGuest> pool, int players = 9)
    {
        if (players is < 5 or > 12) throw new ArgumentOutOfRangeException(nameof(players), "A village has 5–12 people.");
        var npcs = humanName is null ? players : players - 1;
        if (pool.Count < npcs) throw new InvalidOperationException($"Need at least {npcs} villagers, found {pool.Count}.");

        var rng = new Rng(seed);
        var m = new VillageMatch { Id = Guid.NewGuid(), Seed = seed, Rng = rng, VillageName = rng.Pick(VillageRules.VillageNames) };

        if (humanName is not null) m.Players.Add(new Villager { Seat = 0, Name = humanName, IsHuman = true });
        var guests = pool.ToList();
        rng.Shuffle(guests);
        foreach (var g in guests.Take(npcs))
            m.Players.Add(new Villager { Seat = m.Players.Count, Name = g.Name, Guest = g, Traits = g.Traits });

        var roles = VillageRules.Roles(players);
        rng.Shuffle(roles);
        for (var i = 0; i < m.Players.Count; i++) m.Players[i].Role = roles[i];

        VillageAi.Init(m);

        var hooded = m.Players.Where(p => p.Role == VillageRole.Hooded).ToList();
        foreach (var p in m.Players)
        {
            Note(m, p.Seat, p.Role switch
            {
                VillageRole.Hooded => $"You wear the black hood. Your brothers in the hood: {string.Join(", ", hooded.Where(h => h != p).Select(h => h.Name))}.",
                VillageRole.Healer => "You are the Healer. Each night you may protect one person — never the same person two nights in a row.",
                VillageRole.Inquisitor => "You are the Inquisitor. Each night you may question one person and learn whether they wear the hood.",
                VillageRole.Hunter => "You are the Hunter. If you die, you take one person with you.",
                _ => "You are a Villager. You have only your eyes, your voice and your vote.",
            });
        }

        Event(m, "intro", $"Snow closes the pass behind you. {m.VillageName} has {players} souls tonight — and {hooded.Count} of them wear the black hood.");
        StartNight(m, first: true);
        Run(m);
        return m;
    }

    // =====================================================================================
    // the loop
    // =====================================================================================

    public static void Run(VillageMatch m)
    {
        for (var guard = 0; guard < 20_000; guard++)
        {
            var human = m.Human;
            var humanAlive = human is { Alive: true };
            var watching = human is not null && !m.FastForward;

            switch (m.Phase)
            {
                case VillagePhase.Night:
                    if (humanAlive && VillageRules.HasNightAction(human!.Role) && !m.HumanNightDone) return;
                    VillageAi.NightActions(m);
                    ResolveNight(m);
                    break;

                case VillagePhase.Dawn:
                    if (watching) return;
                    StartDiscussion(m);
                    break;

                case VillagePhase.HunterShot:
                    var hunter = m.Players[m.PendingHunter!.Value];
                    if (hunter.IsHuman && !m.FastForward) return;
                    Shoot(m, hunter, VillageAi.HunterTarget(m, hunter));
                    break;

                case VillagePhase.Discussion:
                    if (!AdvanceDiscussion(m)) return;
                    break;

                case VillagePhase.Vote:
                    if (humanAlive && !m.Votes.ContainsKey(human!.Seat)) return;
                    foreach (var p in m.Living.Where(p => !p.IsHuman && !m.Votes.ContainsKey(p.Seat)))
                        m.Votes[p.Seat] = VillageAi.Vote(m, p);
                    ResolveVote(m);
                    break;

                case VillagePhase.Verdict:
                    if (watching) return;
                    StartNight(m, first: false);
                    break;

                case VillagePhase.Finished:
                    return;
            }
        }
        throw new InvalidOperationException("The village loop did not settle.");
    }

    private static void StartNight(VillageMatch m, bool first)
    {
        if (!first) m.Day++;
        if (m.Day > VillageRules.MaxDays)
        {
            Event(m, "end", "The snow never melts. One by one, the last of the village gives up hope.");
            Finish(m, Team.Hooded);
            return;
        }
        m.KillTarget = m.HealTarget = m.InvestigateTarget = null;
        m.HumanNightDone = false;
        m.Phase = VillagePhase.Night;
        Event(m, "night", first ? "Night falls. Doors are barred. Somewhere, a hood is pulled low." : $"Night {m.Day} falls over {m.VillageName}.");
    }

    private static void StartDiscussion(VillageMatch m)
    {
        m.Round = 1;
        BuildSpeakOrder(m);
        m.Phase = VillagePhase.Discussion;
        Event(m, "day", $"Day {m.Day}. The village gathers in the square, breath steaming in the cold.");
    }

    private static void BuildSpeakOrder(VillageMatch m)
    {
        var living = m.Living.Select(p => p.Seat).ToList();
        var start = (m.Day + m.Round) % Math.Max(1, living.Count);
        m.SpeakOrder = living.Skip(start).Concat(living.Take(start)).ToList();
        m.SpeakIndex = 0;
    }

    /// <summary>Returns false while waiting for the human to speak.</summary>
    private static bool AdvanceDiscussion(VillageMatch m)
    {
        while (true)
        {
            while (m.SpeakIndex < m.SpeakOrder.Count)
            {
                var p = m.Players[m.SpeakOrder[m.SpeakIndex]];
                if (!p.Alive) { m.SpeakIndex++; continue; }
                if (p.IsHuman && !m.FastForward) return false;
                VillageAi.Speak(m, p);
                m.SpeakIndex++;
            }
            if (m.Round >= VillageRules.DiscussionRounds) break;
            m.Round++;
            BuildSpeakOrder(m);
        }
        m.Votes.Clear();
        m.Phase = VillagePhase.Vote;
        Event(m, "vote", "The bell rings for the vote. Who hangs at dusk?");
        return true;
    }

    // =====================================================================================
    // human moves
    // =====================================================================================

    public static void NightAct(VillageMatch m, int seat, int? target)
    {
        Require(m, VillagePhase.Night);
        var p = AliveHuman(m, seat);
        if (m.HumanNightDone) throw new VillageRuleException("You have already acted tonight.");

        switch (p.Role)
        {
            case VillageRole.Hooded:
                var victim = Living(m, target, p.Seat);
                if (victim.Role == VillageRole.Hooded) throw new VillageRuleException("You do not kill your own.");
                m.KillTarget = victim.Seat;
                Note(m, seat, $"You mark {victim.Name}. Your brothers will see it done.");
                break;
            case VillageRole.Healer:
                var patient = Living(m, target, null);
                if (p.LastHealed == patient.Seat) throw new VillageRuleException("You cannot protect the same person two nights in a row.");
                m.HealTarget = patient.Seat;
                p.LastHealed = patient.Seat;
                Note(m, seat, $"You watch over {(patient == p ? "yourself" : patient.Name)} tonight.");
                break;
            case VillageRole.Inquisitor:
                m.InvestigateTarget = Living(m, target, p.Seat).Seat;
                break;
            default:
                if (target is not null) throw new VillageRuleException("You have nothing to do at night. Sleep.");
                break;
        }
        m.HumanNightDone = true;
        Run(m);
    }

    public static void Continue(VillageMatch m, int seat)
    {
        if (m.Phase is not (VillagePhase.Dawn or VillagePhase.Verdict)) throw new VillageRuleException("Nothing to continue.");
        if (m.Phase == VillagePhase.Dawn) StartDiscussion(m);
        else StartNight(m, first: false);
        Run(m);
    }

    public static void Speak(VillageMatch m, int seat, StatementKind kind, int? target = null, VillageRole? role = null, bool? hooded = null)
    {
        Require(m, VillagePhase.Discussion);
        var p = AliveHuman(m, seat);
        if (m.SpeakIndex >= m.SpeakOrder.Count || m.SpeakOrder[m.SpeakIndex] != seat) throw new VillageRuleException("Wait for your turn to speak.");

        switch (kind)
        {
            case StatementKind.Accuse:
            case StatementKind.Agree:
            case StatementKind.Defend:
                Living(m, target, seat);
                Say(m, p, kind, target, null, null);
                break;
            case StatementKind.ClaimRole:
                if (role is null) throw new VillageRuleException("Say which role you claim.");
                Say(m, p, kind, null, role, null);
                break;
            case StatementKind.Investigation:
                Living(m, target, seat);
                if (hooded is null) throw new VillageRuleException("Say what your inquiry showed.");
                Say(m, p, kind, target, VillageRole.Inquisitor, hooded);
                break;
            default:
                Say(m, p, StatementKind.Silent, null, null, null);
                break;
        }
        m.SpeakIndex++;
        Run(m);
    }

    public static void CastVote(VillageMatch m, int seat, int target)
    {
        Require(m, VillagePhase.Vote);
        AliveHuman(m, seat);
        if (target != -1) Living(m, target, seat);
        m.Votes[seat] = target;
        Run(m);
    }

    public static void HunterShoot(VillageMatch m, int seat, int target)
    {
        Require(m, VillagePhase.HunterShot);
        if (m.PendingHunter != seat) throw new VillageRuleException("You are not the Hunter.");
        Shoot(m, m.Players[seat], Living(m, target, seat).Seat);
        Run(m);
    }

    /// <summary>A dead human stops watching: the rest of the game plays out at once.</summary>
    public static void WatchToEnd(VillageMatch m, int seat)
    {
        if (m.Players[seat].Alive) throw new VillageRuleException("Only the dead may stop watching.");
        m.FastForward = true;
        Run(m);
    }

    // =====================================================================================
    // speech
    // =====================================================================================

    internal static void Say(VillageMatch m, Villager p, StatementKind kind, int? target, VillageRole? role, bool? hooded)
    {
        var t = target is { } ts ? m.Players[ts] : null;
        var text = VillageAi.Phrase(m, p, kind, t, role, hooded);
        var st = new Statement(m.Day, m.Round, p.Seat, kind, target, role, hooded, text);
        m.Statements.Add(st);
        if (kind is StatementKind.ClaimRole or StatementKind.Investigation) p.ClaimedRole = role;

        Event(m, kind == StatementKind.Silent ? "silent" : "say", kind == StatementKind.Silent ? $"{Who(p)} {(p.IsHuman ? "keep" : "keeps")} quiet." : $"{Who(p)}: “{text}”", p.Seat, target);
        VillageAi.MaybeShowTell(m, p, st);
        VillageAi.OnStatement(m, st);

        // The accused answer with their own words — once a day.
        if (t is { IsHuman: false, Alive: true } && kind is StatementKind.Accuse or StatementKind.Agree or StatementKind.Investigation && hooded != false &&
            !m.Events.Any(e => e.Day == m.Day && e.Kind == "reply" && e.Seat == t.Seat) && t.Guest?.AccusedLine is { Length: > 0 } reply)
            Event(m, "reply", $"{t.Name}: “{reply}”", t.Seat);
    }

    // =====================================================================================
    // resolution
    // =====================================================================================

    private static void ResolveNight(VillageMatch m)
    {
        // The Inquisitor's answer
        var inquisitor = m.Living.FirstOrDefault(p => p.Role == VillageRole.Inquisitor);
        if (inquisitor is not null && m.InvestigateTarget is { } it && m.Players[it].Alive)
        {
            var isHooded = m.Players[it].Role == VillageRole.Hooded;
            inquisitor.Checked[it] = isHooded;
            Note(m, inquisitor.Seat, isHooded
                ? $"Under questioning, {m.Players[it].Name} breaks: they wear the black hood."
                : $"You question {m.Players[it].Name} through the night. They are not one of the Hooded.");
            VillageAi.OnChecked(m, inquisitor, it, isHooded);
        }

        int? victim = null;
        var saved = false;
        if (m.KillTarget is { } k && m.Players[k].Alive)
        {
            if (m.HealTarget == k && m.Living.Any(p => p.Role == VillageRole.Healer))
            {
                saved = true;
                var healer = m.Living.First(p => p.Role == VillageRole.Healer);
                Note(m, healer.Seat, $"Your remedy held. Someone came for {m.Players[k].Name} in the night — and failed.");
                foreach (var h in m.Living.Where(p => p.Role == VillageRole.Hooded))
                    Note(m, h.Seat, $"{m.Players[k].Name} lived. Someone protected them.");
                Event(m, "dawn", "Dawn. A door was found splintered — but nobody died.");
            }
            else
            {
                victim = k;
                Kill(m, m.Players[k], DeathCause.Killed);
            }
        }
        else Event(m, "dawn", "Dawn. Every door still stands. Nobody died tonight.");

        m.LastDawn = new DawnReport(m.Day, victim, saved);
        if (CheckWin(m)) return;
        m.Phase = VillagePhase.Dawn;
        if (victim is { } v && m.Players[v].Role == VillageRole.Hunter) StartHunterShot(m, v, VillagePhase.Dawn);
    }

    private static void ResolveVote(VillageMatch m)
    {
        var tally = m.Votes.Where(kv => kv.Value >= 0 && m.Players[kv.Key].Alive)
            .GroupBy(kv => kv.Value).ToDictionary(g => g.Key, g => g.Count());
        var summary = tally.Count == 0 ? "nobody" : string.Join(", ", tally.OrderByDescending(kv => kv.Value).Select(kv => $"{m.Players[kv.Key].Name} ({kv.Value})"));
        Event(m, "votes", $"Votes: {summary}.");

        int? hanged = null;
        if (tally.Count > 0)
        {
            var top = tally.Values.Max();
            var leaders = tally.Where(kv => kv.Value == top).Select(kv => kv.Key).ToList();
            if (leaders.Count == 1) hanged = leaders[0];
        }

        m.LastVerdict = new VerdictReport(m.Day, new Dictionary<int, int>(m.Votes), hanged);
        VillageAi.OnVerdict(m, hanged);

        if (hanged is { } h)
        {
            Event(m, "hang", $"At dusk the village hangs {m.Players[h].Name}.", h);
            Kill(m, m.Players[h], DeathCause.Hanged);
        }
        else Event(m, "hang", "The village cannot agree. Nobody hangs tonight.");

        if (CheckWin(m)) return;
        m.Phase = VillagePhase.Verdict;
        if (hanged is { } hh && m.Players[hh].Role == VillageRole.Hunter) StartHunterShot(m, hh, VillagePhase.Verdict);
    }

    private static void StartHunterShot(VillageMatch m, int hunter, VillagePhase after)
    {
        m.PendingHunter = hunter;
        m.AfterHunter = after;
        m.Phase = VillagePhase.HunterShot;
        Event(m, "hunter", $"{m.Players[hunter].Name} was the Hunter. With their last breath they raise the crossbow…", hunter);
    }

    private static void Shoot(VillageMatch m, Villager hunter, int target)
    {
        var t = m.Players[target];
        Event(m, "shot", $"The Hunter's bolt finds {t.Name}.", hunter.Seat, target);
        Kill(m, t, DeathCause.Shot);
        m.PendingHunter = null;
        if (CheckWin(m)) return;
        m.Phase = m.AfterHunter;
    }

    private static void Kill(VillageMatch m, Villager p, DeathCause cause)
    {
        p.Alive = false;
        p.DiedDay = m.Day;
        p.DeathCause = cause;
        var how = cause switch
        {
            DeathCause.Killed => $"{p.Name} is found dead in the snow",
            DeathCause.Hanged => $"{p.Name} swings from the gallows",
            _ => $"{p.Name} falls",
        };
        Event(m, "death", $"{how}. {(p.IsHuman ? "You were" : "They were")} {VillageRules.Name(p.Role)}.", p.Seat);
        if (p.Guest?.DeathLine is { Length: > 0 } line) Event(m, "line", $"{p.Name}: “{line}”", p.Seat);
        VillageAi.OnDeath(m, p);
    }

    private static bool CheckWin(VillageMatch m)
    {
        var hooded = m.Living.Count(p => p.Role == VillageRole.Hooded);
        var others = m.Living.Count(p => p.Role != VillageRole.Hooded);
        if (hooded == 0)
        {
            Event(m, "end", "The last black hood is burned in the square. The village is safe — for now.");
            Finish(m, Team.Village);
            return true;
        }
        if (hooded >= others)
        {
            Event(m, "end", "There are as many hoods as honest faces now. The Hooded stop pretending.");
            Finish(m, Team.Hooded);
            return true;
        }
        return false;
    }

    private static void Finish(VillageMatch m, Team winner)
    {
        m.Phase = VillagePhase.Finished;
        m.Winner = winner;
        foreach (var p in m.Players)
            Event(m, "reveal", $"{p.Name} was {VillageRules.Name(p.Role)}{(p.Alive ? "" : " (dead)")}.", p.Seat);
    }

    // =====================================================================================
    // helpers
    // =====================================================================================

    internal static void Event(VillageMatch m, string kind, string text, int? seat = null, int? target = null) =>
        m.Events.Add(new VillageEvent(m.Day, kind, text, seat, target));

    internal static void Note(VillageMatch m, int seat, string text) => m.Notes.Add(new VillageNote(m.Day, seat, text));

    internal static string Who(Villager p) => p.IsHuman ? "You" : p.Name;

    private static void Require(VillageMatch m, VillagePhase phase)
    {
        if (m.Phase != phase) throw new VillageRuleException($"That cannot be done now (it is the {m.Phase} phase).");
    }

    private static Villager AliveHuman(VillageMatch m, int seat)
    {
        if (seat < 0 || seat >= m.Players.Count || !m.Players[seat].IsHuman) throw new VillageRuleException("Not your seat.");
        var p = m.Players[seat];
        return p.Alive ? p : throw new VillageRuleException("The dead cannot do that.");
    }

    private static Villager Living(VillageMatch m, int? target, int? notSeat)
    {
        if (target is not { } t || t < 0 || t >= m.Players.Count || t == notSeat) throw new VillageRuleException("Choose someone else.");
        var p = m.Players[t];
        return p.Alive ? p : throw new VillageRuleException($"{p.Name} is dead.");
    }
}
