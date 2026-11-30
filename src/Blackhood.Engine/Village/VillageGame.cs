namespace Blackhood.Engine.Village;

/// <summary>
/// Blackhood — one Killer in a snowed-in village of 8 to 20 people. The Killer murders at
/// night; every evening the village votes who the Killer is and hangs one person. The dead
/// do not reveal their roles. NPC seats are played by <see cref="VillageAi"/>; the human seat
/// waits for actions. A match without a human plays itself to the end (used by the simulator).
/// </summary>
public static class VillageGame
{
    // =====================================================================================
    // setup
    // =====================================================================================

    public static VillageMatch Create(string? humanName, int seed, IReadOnlyList<TableGuest> pool, int players = 12, HostKind? host = null)
    {
        if (players is < VillageRules.MinPlayers or > VillageRules.MaxPlayers)
            throw new ArgumentOutOfRangeException(nameof(players), $"A village has {VillageRules.MinPlayers}–{VillageRules.MaxPlayers} people.");

        var rng = new Rng(seed);
        var m = new VillageMatch
        {
            Id = Guid.NewGuid(),
            Seed = seed,
            Rng = rng,
            VillageName = rng.Pick(VillageRules.VillageNames),
            Host = host ?? (HostKind)rng.Next(5),
            Manner = (KillerManner)rng.Next(6),
            MaxDays = VillageRules.MaxDaysFor(players),
        };

        if (humanName is not null) m.Players.Add(new Villager { Seat = 0, Name = humanName, IsHuman = true });
        var npcs = players - m.Players.Count;
        var guests = pool.ToList();
        rng.Shuffle(guests);
        guests = guests.Take(npcs).ToList();
        var used = new HashSet<string>(guests.Select(g => g.Name));
        if (humanName is not null) used.Add(humanName);
        guests.AddRange(Townsfolk.Generate(rng, npcs - guests.Count, used));
        foreach (var g in guests)
            m.Players.Add(new Villager { Seat = m.Players.Count, Name = g.Name, Guest = g, Traits = g.Traits });
        foreach (var p in m.Players) p.Look = Looks.Random(rng);

        var deck = VillageRules.Deck(players, rng);
        rng.Shuffle(deck);
        for (var i = 0; i < m.Players.Count; i++) m.Players[i].Role = deck[i];

        VillageAi.Init(m);
        var h = HostInfo.Of(m.Host);
        Event(m, "host", $"{h.Name}, {h.Title}: “{h.Say(h.Greeting, m)}”");
        Event(m, "intro", $"Snow closes the pass behind you. {m.VillageName} has {players} souls this winter — and one of them is a killer.");

        foreach (var p in m.Players)
        {
            Note(m, p.Seat, $"You are {VillageRules.As(p.Role)}. {VillageRules.Description(p.Role)}");
            switch (p.Role)
            {
                case VillageRole.Killer:
                    Note(m, p.Seat, $"You kill as {VillageRules.MannerName(m.Manner)}. {VillageRules.MannerDescription(m.Manner)}");
                    break;
                case VillageRole.Twin:
                    var twin = m.Players.First(o => o != p && o.Role == VillageRole.Twin);
                    p.Known[twin.Seat] = VillageRole.Twin;
                    Note(m, p.Seat, $"Your twin is {Who(twin)}.");
                    break;
                case VillageRole.Witness:
                    var names = m.Players.Where(o => o != p && o.Role != VillageRole.Killer).ToList();
                    rng.Shuffle(names);
                    var three = names.Take(2).Append(m.Killer!).ToList();
                    rng.Shuffle(three);
                    Note(m, p.Seat, $"On the first night you saw a figure in the snow. It was one of these three: {string.Join(", ", three.Select(Who))}.");
                    VillageAi.OnWitness(m, p, three.Select(t => t.Seat).ToList());
                    break;
            }
        }

        StartNight(m, first: true);
        Run(m);
        return m;
    }

    // =====================================================================================
    // the loop
    // =====================================================================================

    public static void Run(VillageMatch m)
    {
        for (var guard = 0; guard < 50_000; guard++)
        {
            var human = m.Human;
            var watching = human is not null && !m.FastForward;

            switch (m.Phase)
            {
                case VillagePhase.Night:
                    if (human is not null && NightPending(m, human) is not null) return;
                    VillageAi.NightActions(m);
                    ResolveNight(m);
                    break;

                case VillagePhase.Dawn:
                    if (human is not null && ConfessPending(m, human)) return;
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
                    if (human is { Alive: true } && human.Seat != m.SickSeat && !m.Votes.ContainsKey(human.Seat) && !m.FastForward) return;
                    foreach (var p in m.Living.Where(p => !m.Votes.ContainsKey(p.Seat) && p.Seat != m.SickSeat))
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
        if (m.Day > m.MaxDays)
        {
            Event(m, "end", $"The thaw comes. In the night the pass opens — and the Killer slips away over the mountains. It was {m.Killer!.Name}.");
            Finish(m, Team.Killer);
            return;
        }
        m.Night.Clear();
        m.HumanNightDone = false;
        m.SickSeat = null;
        m.Phase = VillagePhase.Night;
        var h = HostInfo.Of(m.Host);
        Event(m, "night", h.Say(h.NightFalls, m));
        if (m.Event == TownEvent.Blizzard) Event(m, "night", "The blizzard howls. Nobody leaves their house tonight.");

        // The NPC Killer chooses now, so that a human Herbalist can learn who is attacked.
        var killer = m.Killer;
        if (killer is { Alive: true, IsHuman: false } && KillerActs(m))
            m.Night[killer.Seat] = VillageAi.KillerChoice(m, killer);
    }

    private static bool KillerActs(VillageMatch m) => !m.KillerWounded && m.Event is not (TownEvent.Feast or TownEvent.Blizzard);

    private static void StartDiscussion(VillageMatch m)
    {
        m.Round = 1;
        m.Rounds = m.Event == TownEvent.MarketDay ? 3 : 2;
        BuildSpeakOrder(m);
        m.Phase = VillagePhase.Discussion;
        Event(m, "day", $"Day {m.Day}. The village gathers in the square, breath steaming in the cold.");
    }

    /// <summary>Full rounds first; the last round belongs to those accused today (and the human).</summary>
    private static void BuildSpeakOrder(VillageMatch m)
    {
        var living = m.Living.Select(p => p.Seat).ToList();
        var start = (m.Day * 3 + m.Round) % Math.Max(1, living.Count);
        var order = living.Skip(start).Concat(living.Take(start)).ToList();
        if (m.Round == m.Rounds)
        {
            var accused = AccusedToday(m);
            order = order.Where(s => accused.Contains(s) || m.Players[s].IsHuman).ToList();
        }
        m.SpeakOrder = order;
        m.SpeakIndex = 0;
    }

    public static HashSet<int> AccusedToday(VillageMatch m) =>
        m.Today.Where(s => s.Target is not null && (s.Kind is StatementKind.Accuse or StatementKind.Agree or StatementKind.Saw
                                                    || (s.Kind == StatementKind.Reveal && s.Role == VillageRole.Killer)))
            .Select(s => s.Target!.Value).ToHashSet();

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
                if (!p.IsHuman) VillageAi.Speak(m, p);
                m.SpeakIndex++;
            }
            if (m.Round >= m.Rounds) break;
            m.Round++;
            BuildSpeakOrder(m);
        }
        m.Votes.Clear();
        m.JudgeCancel = false;
        m.Phase = VillagePhase.Vote;
        var h = HostInfo.Of(m.Host);
        Event(m, "vote", h.Say(h.VoteCall, m));
        if (m.SickSeat is { } sick && m.Players[sick].Alive) Event(m, "vote", $"{m.Players[sick].Name} bears the plague mark and cannot vote today.", sick);
        return true;
    }

    // =====================================================================================
    // what the human must do
    // =====================================================================================

    public static PendingAction? NightPending(VillageMatch m, Villager p)
    {
        if (m.Phase != VillagePhase.Night || !p.Alive || m.HumanNightDone || m.Event == TownEvent.Blizzard) return null;
        var others = m.Living.Where(o => o != p).Select(o => o.Seat).ToList();
        var everyone = m.Living.Select(o => o.Seat).ToList();
        if (p.Role == VillageRole.Killer)
            return KillerActs(m) ? new PendingAction("kill", others, Picks: m.Event == TownEvent.FullMoon ? Math.Min(2, others.Count) : 1) : null;
        if (m.PowersLost) return null;
        return p.Role switch
        {
            VillageRole.Healer => new PendingAction("heal", everyone.Where(s => s != p.LastHealed).ToList()),
            VillageRole.Watchman => new PendingAction("guard", others),
            VillageRole.Beggar => new PendingAction("watch", others),
            VillageRole.Tracker => new PendingAction("track", others),
            VillageRole.Innkeeper => new PendingAction("drunk", others),
            VillageRole.Blacksmith when !p.AbilityUsed => new PendingAction("shield", everyone, Optional: true),
            VillageRole.Bellringer when !p.AbilityUsed => new PendingAction("ring", [], Optional: true),
            VillageRole.Matchmaker when m.Day == 1 && !p.AbilityUsed => new PendingAction("bind", everyone, Picks: 2),
            VillageRole.Herbalist when !p.AbilityUsed && Attacked(m).Count > 0 =>
                new PendingAction("potion", Attacked(m), Optional: true, Info: $"Tonight {string.Join(" and ", Attacked(m).Select(s => Who(m.Players[s])))} will be attacked."),
            _ => null,
        };
    }

    /// <summary>Who the Killer is going for tonight (what the Herbalist senses).</summary>
    private static List<int> Attacked(VillageMatch m)
    {
        var killer = m.Killer;
        if (killer is null || !killer.Alive || !m.Night.TryGetValue(killer.Seat, out var c)) return [];
        return new[] { c.Target, c.Target2 }.Where(t => t is not null).Select(t => t!.Value).Distinct().ToList();
    }

    public static bool ConfessPending(VillageMatch m, Villager p) =>
        m.Phase == VillagePhase.Dawn && p.Alive && p.Role == VillageRole.Confessor && !m.ConfessedToday && !m.PowersLost
        && m.Event != TownEvent.Fog && !m.FastForward;

    // =====================================================================================
    // human moves
    // =====================================================================================

    public static void NightAct(VillageMatch m, int seat, int? target, int? target2 = null)
    {
        Require(m, VillagePhase.Night);
        var p = AliveHuman(m, seat);
        var pending = NightPending(m, p) ?? throw new VillageRuleException("You have nothing to do tonight. Sleep.");

        if (target is null)
        {
            if (!pending.Optional) throw new VillageRuleException("Choose someone.");
        }
        else if (pending.Kind == "ring")
        {
            if (target != seat) throw new VillageRuleException("Ring the bell, or let it be.");
        }
        else
        {
            if (!pending.Targets.Contains(target.Value)) throw new VillageRuleException("You cannot choose them.");
            if (pending.Picks == 2)
            {
                if (target2 is null || target2 == target || !pending.Targets.Contains(target2.Value)) throw new VillageRuleException("Choose two different people.");
            }
            else target2 = null;
        }

        if (target is not null)
        {
            m.Night[seat] = new NightChoice(target, target2);
            if (p.Role == VillageRole.Healer) p.LastHealed = target;
            Note(m, seat, pending.Kind switch
            {
                "kill" => $"You choose {string.Join(" and ", new[] { target, target2 }.Where(t => t is not null).Select(t => m.Players[t!.Value].Name))}.",
                "heal" => $"You watch over {(target == seat ? "yourself" : m.Players[target.Value].Name)} tonight.",
                "guard" => $"You stand guard at {m.Players[target.Value].Name}'s door.",
                "watch" => $"You sit in the snow outside {m.Players[target.Value].Name}'s house.",
                "track" => $"You follow {m.Players[target.Value].Name} into the dark.",
                "drunk" => $"You pour {m.Players[target.Value].Name} drink after drink.",
                "shield" => $"You forge a shield for {(target == seat ? "yourself" : m.Players[target.Value].Name)}.",
                "potion" => $"You give your potion of life to {m.Players[target.Value].Name}.",
                "bind" => $"You bind {m.Players[target.Value].Name} and {m.Players[target2!.Value].Name}.",
                "ring" => "At midnight you climb the tower and ring the bell.",
                _ => "",
            });
        }
        m.HumanNightDone = true;
        Run(m);
    }

    public static void Confess(VillageMatch m, int seat, int target)
    {
        var p = AliveHuman(m, seat);
        if (!ConfessPending(m, p)) throw new VillageRuleException("You cannot hear a confession now.");
        Confess(m, p, Living(m, target, seat));
        Run(m);
    }

    public static void Continue(VillageMatch m, int seat)
    {
        if (m.Phase is not (VillagePhase.Dawn or VillagePhase.Verdict)) throw new VillageRuleException("Nothing to continue.");
        if (m.Phase == VillagePhase.Dawn)
        {
            if (m.Players[seat] is { } p && ConfessPending(m, p)) throw new VillageRuleException("First choose whose confession to hear.");
            StartDiscussion(m);
        }
        else StartNight(m, first: false);
        Run(m);
    }

    public static void Speak(VillageMatch m, int seat, StatementKind kind, int? target = null, VillageRole? role = null, int? target2 = null)
    {
        Require(m, VillagePhase.Discussion);
        var p = AliveHuman(m, seat);
        if (m.SpeakIndex >= m.SpeakOrder.Count || m.SpeakOrder[m.SpeakIndex] != seat) throw new VillageRuleException("Wait for your turn to speak.");
        if (p.Role == VillageRole.Monk && kind != StatementKind.Silent && !m.PowersLost) throw new VillageRuleException("You have taken a vow of silence.");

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
                Say(m, p, kind, null, null, role);
                break;
            case StatementKind.Reveal:
                Living(m, target, seat);
                if (role is null) throw new VillageRuleException("Say what you know about them.");
                Say(m, p, kind, target, null, role);
                break;
            case StatementKind.Saw:
                Living(m, target, seat);
                if (target2 is not { } house || house < 0 || house >= m.Players.Count || house == target) throw new VillageRuleException("Say at whose door you saw them.");
                Say(m, p, kind, target, house, null);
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
        if (seat == m.SickSeat) throw new VillageRuleException("You bear the plague mark. You cannot vote today.");
        if (target == -1 && m.Host == HostKind.Witchfinder) throw new VillageRuleException("The Witchfinder allows no abstaining.");
        if (target != -1) Living(m, target, seat);
        m.Votes[seat] = target;
        Run(m);
    }

    /// <summary>The human Judge cancels today's hanging (once a game).</summary>
    public static void Pardon(VillageMatch m, int seat)
    {
        Require(m, VillagePhase.Vote);
        var p = AliveHuman(m, seat);
        if (p.Role != VillageRole.Judge || p.AbilityUsed || m.PowersLost) throw new VillageRuleException("You have no power to pardon.");
        p.AbilityUsed = true;
        m.JudgeCancel = true;
        Note(m, seat, "You have decided: nobody hangs today.");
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
    // speech and confession
    // =====================================================================================

    internal static void Say(VillageMatch m, Villager p, StatementKind kind, int? target, int? target2, VillageRole? role)
    {
        var text = VillageAi.Phrase(m, p, kind, target is { } t1 ? m.Players[t1] : null, target2 is { } t2 ? m.Players[t2] : null, role);
        var st = new Statement(m.Day, m.Round, p.Seat, kind, target, target2, role, text);
        m.Statements.Add(st);
        if (kind == StatementKind.ClaimRole) p.ClaimedRole = role;
        if (kind == StatementKind.Reveal) p.ClaimedRole = VillageRole.Confessor;

        Event(m, kind == StatementKind.Silent ? "silent" : "say",
            kind == StatementKind.Silent ? $"{Who(p)} {(p.IsHuman ? "keep" : "keeps")} quiet." : $"{Who(p)}: “{text}”", p.Seat, target);

        if (kind == StatementKind.ClaimRole && role == VillageRole.Mayor && p.Role == VillageRole.Mayor && !m.MayorRevealed && !m.PowersLost)
        {
            m.MayorRevealed = true;
            Event(m, "mayor", $"{p.Name} shows the chain of office. From now on the Mayor's vote counts twice.", p.Seat);
        }

        VillageAi.MaybeShowTell(m, p, st);
        VillageAi.OnStatement(m, st);

        // The accused answer with their own words — once a day.
        var accused = target is { } at ? m.Players[at] : null;
        var accusing = kind is StatementKind.Accuse or StatementKind.Agree or StatementKind.Saw || (kind == StatementKind.Reveal && role == VillageRole.Killer);
        if (accusing && accused is { IsHuman: false, Alive: true } && accused.Role != VillageRole.Monk &&
            !m.Events.Any(e => e.Day == m.Day && e.Kind == "reply" && e.Seat == accused.Seat) && accused.Guest?.AccusedLine is { Length: > 0 } reply)
            Event(m, "reply", $"{accused.Name}: “{reply}”", accused.Seat);
    }

    internal static void Confess(VillageMatch m, Villager confessor, Villager target)
    {
        m.ConfessedToday = true;
        var shown = target.Role;
        if (target.Role == VillageRole.Killer && m.Manner == KillerManner.Strangler && !target.AbilityUsed)
        {
            shown = VillageRole.Villager;
            target.AbilityUsed = true;
        }
        confessor.Known[target.Seat] = shown;
        Note(m, confessor.Seat, shown == VillageRole.Killer
            ? $"{target.Name} breaks down in the confessional. They are the Killer."
            : $"{target.Name} confesses to you: they are {VillageRules.As(shown)}.");
        VillageAi.OnKnown(m, confessor, target.Seat, shown);
    }

    // =====================================================================================
    // the night
    // =====================================================================================

    private static void ResolveNight(VillageMatch m)
    {
        var night = m.Day;
        var host = HostInfo.Of(m.Host);
        var dead = new List<int>();
        var survived = new List<int>();
        var knightSaves = new List<int>();
        var killedByKiller = false;

        int? Choice(Villager p) => m.Night.TryGetValue(p.Seat, out var c) ? c.Target : null;
        Villager? Holder(VillageRole r) => m.Living.FirstOrDefault(p => p.Role == r);

        // The Matchmaker's knot is tied on the first night, whatever else happens.
        var matchmaker = Holder(VillageRole.Matchmaker);
        if (matchmaker is not null && !m.PowersLost && m.Night.TryGetValue(matchmaker.Seat, out var bind) && bind.Target2 is { } b2 && !matchmaker.AbilityUsed)
        {
            matchmaker.AbilityUsed = true;
            var a = m.Players[bind.Target!.Value];
            var b = m.Players[b2];
            a.BoundTo = b.Seat;
            b.BoundTo = a.Seat;
            Note(m, matchmaker.Seat, $"{a.Name} and {b.Name} are bound now — in life and in death.");
            foreach (var x in new[] { a, b }) Note(m, x.Seat, $"You wake with a red thread around your wrist. You are bound to {Who(x == a ? b : a)}: if one of you dies, so does the other.");
        }

        var bellringer = Holder(VillageRole.Bellringer);
        var rang = bellringer is not null && !m.PowersLost && !bellringer.AbilityUsed && m.Night.ContainsKey(bellringer.Seat);
        if (rang)
        {
            bellringer!.AbilityUsed = true;
            Event(m, "bell", "At midnight the church bell rings and rings. Every door stays shut.");
        }

        var visits = new List<(int Visitor, int House)>();
        int? heal = null, guard = null, shield = null, potion = null;
        Villager? watchman = null;
        var killTargets = new List<int>();

        if (m.Event != TownEvent.Blizzard && !rang)
        {
            // 1. The Innkeeper gets someone drunk.
            var blocked = new HashSet<int>();
            var innkeeper = Holder(VillageRole.Innkeeper);
            if (innkeeper is not null && !m.PowersLost && Choice(innkeeper) is { } drunk)
            {
                blocked.Add(drunk);
                visits.Add((innkeeper.Seat, drunk));
                Note(m, drunk, "You drank too much at the inn last night. You remember nothing after the third cup.");
            }
            bool Acts(Villager? p) => p is not null && !blocked.Contains(p.Seat) && (p.Role == VillageRole.Killer || !m.PowersLost);

            // 2. The Killer.
            var killer = m.Killer;
            var killerActs = killer is { Alive: true } && Acts(killer) && KillerActs(m) && m.Night.ContainsKey(killer.Seat);
            if (killer is { Alive: true } && blocked.Contains(killer.Seat) && m.Night.ContainsKey(killer.Seat))
                Note(m, killer.Seat, "The wine was stronger than your will. Tonight you killed no one.");
            if (killerActs)
            {
                var c = m.Night[killer!.Seat];
                killTargets = new[] { c.Target, c.Target2 }.Where(t => t is not null).Select(t => t!.Value).Distinct().ToList();
                foreach (var t in killTargets) visits.Add((killer.Seat, t));
            }
            m.KillerWounded = false;

            // 3. Protection.
            var healer = Holder(VillageRole.Healer);
            if (Acts(healer) && Choice(healer!) is { } ht) { heal = ht; visits.Add((healer!.Seat, ht)); }
            watchman = Holder(VillageRole.Watchman);
            if (Acts(watchman) && Choice(watchman!) is { } gt) { guard = gt; visits.Add((watchman!.Seat, gt)); } else watchman = null;
            var smith = Holder(VillageRole.Blacksmith);
            if (Acts(smith) && !smith!.AbilityUsed && Choice(smith) is { } st) { shield = st; smith.AbilityUsed = true; visits.Add((smith.Seat, st)); }
            var herbalist = Holder(VillageRole.Herbalist);
            if (Acts(herbalist))
            {
                if (killTargets.Count > 0)
                    Note(m, herbalist!.Seat, $"Your herbs whisper: tonight {string.Join(" and ", killTargets.Select(t => m.Players[t].Name))} {(killTargets.Count > 1 ? "were" : "was")} attacked.");
                if (!herbalist!.AbilityUsed && Choice(herbalist) is { } pt) { potion = pt; herbalist.AbilityUsed = true; visits.Add((herbalist.Seat, pt)); }
            }

            // 4. The attacks.
            foreach (var t in killTargets)
            {
                var victim = m.Players[t];
                if (!victim.Alive) continue;
                if (m.Manner == KillerManner.Preacher && victim.Role == VillageRole.Confessor) continue;
                if (watchman is { Alive: true } && guard == t && watchman.Seat != t)
                {
                    Kill(m, watchman, DeathCause.Killed, dead);
                    killedByKiller = true;
                    m.KillerWounded = true;
                    Note(m, killer!.Seat, $"Someone stood in your way at {victim.Name}'s door. You killed them — but you are wounded. Tomorrow night you cannot kill.");
                    continue;
                }
                if (heal == t && m.Manner != KillerManner.Butcher)
                {
                    survived.Add(t);
                    Note(m, healer!.Seat, $"Your remedy held. Someone came for {Who(victim)} in the night — and failed.");
                    Note(m, killer!.Seat, $"{victim.Name} lived. Someone protected them.");
                    continue;
                }
                if (shield == t)
                {
                    survived.Add(t);
                    Note(m, smith!.Seat, $"Your shield turned the blade aimed at {Who(victim)}.");
                    Note(m, killer!.Seat, $"Your blade struck iron. {victim.Name} lived.");
                    continue;
                }
                if (potion == t)
                {
                    survived.Add(t);
                    Note(m, herbalist!.Seat, $"Your potion of life saved {Who(victim)}.");
                    Note(m, killer!.Seat, $"{victim.Name} should be dead. Somehow they breathe.");
                    continue;
                }
                if (victim.Role is VillageRole.Knight or VillageRole.Elder && !victim.ArmourUsed && !m.PowersLost)
                {
                    victim.ArmourUsed = true;
                    knightSaves.Add(t);
                    Note(m, victim.Seat, victim.Role == VillageRole.Knight ? "Someone attacked you in the night. Your armour held — it will not hold again." : "Someone came for you in the night. You are old, but not that easy to kill. Next time you will be.");
                    continue;
                }
                if (m.Manner == KillerManner.Poisoner)
                {
                    victim.PoisonDueNight ??= night + 1;
                    Note(m, killer!.Seat, $"The poison is in {victim.Name}'s cup. Tomorrow night it will work.");
                    continue;
                }
                Kill(m, victim, DeathCause.Killed, dead);
                killedByKiller = true;
            }

            // 5. Information.
            if (m.Event != TownEvent.Fog)
            {
                var beggar = Holder(VillageRole.Beggar);
                if (Acts(beggar) && Choice(beggar!) is { } house)
                {
                    var seen = visits.Where(v => v.House == house && v.Visitor != beggar!.Seat).Select(v => v.Visitor).Distinct().ToList();
                    seen = Disguise(m, seen, beggar!);
                    Note(m, beggar!.Seat, seen.Count == 0
                        ? $"You sat outside {m.Players[house].Name}'s house all night. Nobody came."
                        : $"Outside {m.Players[house].Name}'s house last night you saw: {string.Join(", ", seen.Select(s => m.Players[s].Name))}.");
                    VillageAi.OnSeen(m, beggar, house, seen, true);
                }
                var tracker = Holder(VillageRole.Tracker);
                if (Acts(tracker) && Choice(tracker!) is { } followed)
                {
                    var went = visits.Where(v => v.Visitor == followed).Select(v => v.House).Distinct().ToList();
                    var f = m.Players[followed];
                    if (f.Role == VillageRole.Killer && m.Manner == KillerManner.Shadow) went = [];
                    if (f.Role == VillageRole.Killer && m.Manner == KillerManner.Framer && !f.AbilityUsed && went.Count > 0)
                    {
                        f.AbilityUsed = true;
                        var decoys = m.Living.Where(o => o != f && o != tracker && !went.Contains(o.Seat)).ToList();
                        if (decoys.Count > 0) went = [m.Rng.Pick(decoys).Seat];
                    }
                    Note(m, tracker!.Seat, went.Count == 0
                        ? $"You followed {f.Name} all night. They never left their house."
                        : $"You followed {f.Name}. They went to {string.Join(", ", went.Select(s => m.Players[s].Name))}'s house.");
                    VillageAi.OnSeen(m, tracker, followed, went, false);
                }
            }
        }

        // Poison works the following night, unless someone protects the victim then.
        foreach (var p in m.Living.Where(p => p.PoisonDueNight == night).ToList())
        {
            p.PoisonDueNight = null;
            if (heal == p.Seat || shield == p.Seat || potion == p.Seat) { survived.Add(p.Seat); continue; }
            Kill(m, p, DeathCause.Poisoned, dead);
        }

        // Dawn
        if (dead.Count == 0 && survived.Count == 0 && knightSaves.Count == 0) Event(m, "dawn", host.Say(host.NobodyDied, m));
        if (survived.Count > 0) Event(m, "dawn", host.Say(host.Splintered, m));
        foreach (var k in knightSaves) Event(m, "dawn", $"{m.Players[k].Name} was attacked in the night — and survived.", k);

        string? clue = null;
        if (killedByKiller && host.ClueEvery > 0 && night % host.ClueEvery == 0 && m.Killer is { } kk)
        {
            var left = Look.Features.Where(f => !m.CluesGiven.Contains(f)).ToList();
            if (left.Count > 0)
            {
                var feature = m.Rng.Pick(left);
                m.CluesGiven.Add(feature);
                clue = Looks.Clue(feature, kk.Look);
                Event(m, "clue", $"{host.Name}: “{clue}”");
                VillageAi.OnClue(m, feature, kk.Look.Get(feature));
            }
        }

        // The event of the new day
        m.Event = TownEvent.None;
        if (m.Day >= (m.Host == HostKind.JesterKing ? 1 : 2) && m.Rng.Chance(host.EventChance))
        {
            m.Event = (TownEvent)(1 + m.Rng.Next(7));
            Event(m, "event", $"{VillageRules.EventName(m.Event)}. {VillageRules.EventText(m.Event)}");
            if (m.Event == TownEvent.PlagueMark) m.SickSeat = m.Rng.Pick(m.Living.ToList()).Seat;
        }

        m.LastDawn = new DawnReport(m.Day, dead, survived.Concat(knightSaves).Distinct().ToList(), clue, m.Event);
        m.ConfessedToday = false;
        if (CheckWin(m)) return;
        m.Phase = VillagePhase.Dawn;

        var confessor = m.Living.FirstOrDefault(p => p.Role == VillageRole.Confessor && !p.IsHuman);
        if (confessor is not null && !m.PowersLost && m.Event != TownEvent.Fog && VillageAi.ConfessTarget(m, confessor) is { } ct)
            Confess(m, confessor, m.Players[ct]);

        if (m.PendingHunter is not null) StartHunterShot(m, VillagePhase.Dawn);
    }

    /// <summary>The Shadow is never seen; the Framer once puts someone else in their place.</summary>
    private static List<int> Disguise(VillageMatch m, List<int> seen, Villager watcher)
    {
        var killer = m.Killer;
        if (killer is null || !seen.Contains(killer.Seat)) return seen;
        if (m.Manner == KillerManner.Shadow) return seen.Where(s => s != killer.Seat).ToList();
        if (m.Manner == KillerManner.Framer && !killer.AbilityUsed)
        {
            killer.AbilityUsed = true;
            var decoys = m.Living.Where(o => o != killer && o != watcher && !seen.Contains(o.Seat)).ToList();
            if (decoys.Count > 0) return seen.Select(s => s == killer.Seat ? m.Rng.Pick(decoys).Seat : s).ToList();
        }
        return seen;
    }

    // =====================================================================================
    // the evening
    // =====================================================================================

    private static void ResolveVote(VillageMatch m)
    {
        var host = HostInfo.Of(m.Host);
        var tally = new Dictionary<int, double>();
        foreach (var (voter, target) in m.Votes)
        {
            if (target < 0 || !m.Players[voter].Alive || !m.Players[target].Alive) continue;
            var weight = m.MayorRevealed && m.Players[voter].Role == VillageRole.Mayor && !m.PowersLost ? 2.0 : 1.0;
            if (m.Players[target].Role == VillageRole.Killer && m.Manner == KillerManner.Preacher) weight *= 0.5;
            tally[target] = tally.GetValueOrDefault(target) + weight;
        }
        var ordered = tally.OrderByDescending(kv => kv.Value).ToList();
        Event(m, "votes", ordered.Count == 0 ? "Votes: nobody." : "Votes: " + string.Join(", ", ordered.Select(kv => $"{m.Players[kv.Key].Name} ({kv.Value:0.#})")) + ".");

        var hanged = new List<int>();
        if (m.Event == TownEvent.Feast) Event(m, "hang", "It is a feast day. The rope stays coiled.");
        else if (ordered.Count > 0)
        {
            var top = ordered[0].Value;
            var leaders = ordered.Where(kv => kv.Value == top).Select(kv => kv.Key).ToList();
            if (m.Event == TownEvent.WitchHunt)
            {
                if (leaders.Count <= 2) hanged.AddRange(leaders);
                if (leaders.Count == 1 && ordered.Count > 1)
                {
                    var second = ordered[1].Value;
                    var seconds = ordered.Where(kv => kv.Value == second).Select(kv => kv.Key).ToList();
                    if (seconds.Count == 1) hanged.Add(seconds[0]);
                }
            }
            else if (leaders.Count == 1) hanged.Add(leaders[0]);
            else if (m.Host == HostKind.Witchfinder && leaders.Count == 2) hanged.AddRange(leaders);
        }

        // Mercy
        string? pardon = null;
        if (hanged.Count > 0)
        {
            var judge = m.Living.FirstOrDefault(p => p.Role == VillageRole.Judge);
            if (m.JudgeCancel) pardon = "The Judge raises a hand. By law, nobody hangs today.";
            else if (judge is { IsHuman: false, AbilityUsed: false } && !m.PowersLost && hanged.Any(h => VillageAi.Trusts(m, judge, m.Players[h])))
            {
                judge.AbilityUsed = true;
                pardon = $"{judge.Name} stands: “I am the Judge, and I forbid it.” Nobody hangs today.";
            }
            else if (m.Host == HostKind.Abbess && !m.AbbessPardonUsed && ordered.Count > 1 && ordered[0].Value - ordered[1].Value <= 1)
            {
                m.AbbessPardonUsed = true;
                pardon = "The Abbess steps between the crowd and the rope. “So close a vote is no judgement. Not today.”";
            }
        }

        m.LastVerdict = new VerdictReport(m.Day, new Dictionary<int, int>(m.Votes), tally, pardon is null ? hanged : [], pardon);
        if (pardon is not null) { Event(m, "hang", pardon); hanged.Clear(); }
        else if (hanged.Count == 0 && m.Event != TownEvent.Feast) Event(m, "hang", host.Say(host.NoHanging, m));

        foreach (var h in hanged)
        {
            var p = m.Players[h];
            Kill(m, p, DeathCause.Hanged, null);
            if (p.Role == VillageRole.Elder && !m.PowersLost)
            {
                m.PowersLost = true;
                Event(m, "elder", $"{p.Name} was the Elder. As the rope tightens, every candle in the village goes out. Whatever gifts you had are gone.", h);
            }
        }
        VillageAi.OnVerdict(m, hanged);

        if (CheckWin(m)) return;
        if (hanged.Count > 0) Event(m, "dusk", "The village goes home in silence. The killings have not stopped — they hanged the wrong one.");
        m.Phase = VillagePhase.Verdict;
        if (m.PendingHunter is not null) StartHunterShot(m, VillagePhase.Verdict);
    }

    private static void StartHunterShot(VillageMatch m, VillagePhase after)
    {
        m.AfterHunter = after;
        m.Phase = VillagePhase.HunterShot;
        Event(m, "hunter", $"{m.Players[m.PendingHunter!.Value].Name} was the Hunter. With their last breath they raise the crossbow…", m.PendingHunter);
    }

    private static void Shoot(VillageMatch m, Villager hunter, int target)
    {
        m.PendingHunter = null;
        Event(m, "shot", $"The Hunter's bolt finds {m.Players[target].Name}.", hunter.Seat, target);
        Kill(m, m.Players[target], DeathCause.Shot, null);
        if (CheckWin(m)) return;
        m.Phase = m.PendingHunter is not null ? VillagePhase.HunterShot : m.AfterHunter;
    }

    private static void Kill(VillageMatch m, Villager p, DeathCause cause, List<int>? dead)
    {
        if (!p.Alive) return;
        p.Alive = false;
        p.DiedDay = m.Day;
        p.DeathCause = cause;
        dead?.Add(p.Seat);
        var host = HostInfo.Of(m.Host);

        var text = cause switch
        {
            DeathCause.Killed => host.Say(host.FoundDead, m, p.Name),
            DeathCause.Poisoned => $"{p.Name} died in their sleep. Their lips are blue.",
            DeathCause.Hanged => host.Say(host.Hanged, m, p.Name),
            DeathCause.Shot => $"{p.Name} falls with a bolt in their chest.",
            _ => $"{p.Name} died of grief, their hand still reaching for {(p.BoundTo is { } b ? m.Players[b].Name : "someone")}.",
        };
        Event(m, "death", text, p.Seat);
        var lastWord = !(cause == DeathCause.Hanged && m.Host == HostKind.Gravedigger);
        if (lastWord && p.Guest?.DeathLine is { Length: > 0 } line) Event(m, "line", $"{p.Name}: “{line}”", p.Seat);

        if (!m.PowersLost)
        {
            var digger = m.Living.FirstOrDefault(o => o.Role == VillageRole.Gravedigger);
            if (digger is not null)
            {
                digger.Known[p.Seat] = p.Role;
                Note(m, digger.Seat, $"You washed {p.Name}'s body. They were {VillageRules.As(p.Role)}.");
                VillageAi.OnKnown(m, digger, p.Seat, p.Role);
            }

            if (p.Role is VillageRole.Confessor or VillageRole.Healer)
            {
                var apprentice = m.Living.FirstOrDefault(o => o.Role == VillageRole.Apprentice);
                if (apprentice is not null)
                {
                    apprentice.Role = p.Role;
                    apprentice.LastHealed = null;
                    Note(m, apprentice.Seat, $"Your master is dead. You are {VillageRules.As(p.Role)} now. {VillageRules.Description(p.Role)}");
                }
            }

            if (p.Role == VillageRole.Hunter) m.PendingHunter ??= p.Seat;
        }

        VillageAi.OnDeath(m, p);
        if (p.BoundTo is { } partner && m.Players[partner].Alive) Kill(m, m.Players[partner], DeathCause.Grief, dead);
    }

    private static bool CheckWin(VillageMatch m)
    {
        var killer = m.Killer;
        var host = HostInfo.Of(m.Host);
        if (killer is null || !killer.Alive)
        {
            Event(m, "end", $"{killer?.Name} was the Killer. {host.Say(host.VillageWins, m)}");
            Finish(m, Team.Village);
            return true;
        }
        if (m.Living.Count() <= 2)
        {
            Event(m, "end", $"{killer.Name} was the Killer. {host.Say(host.KillerWins, m)}");
            Finish(m, Team.Killer);
            return true;
        }
        return false;
    }

    private static void Finish(VillageMatch m, Team winner)
    {
        m.Phase = VillagePhase.Finished;
        m.Winner = winner;
        m.PendingHunter = null;
        Event(m, "reveal", $"The Killer killed as {VillageRules.MannerName(m.Manner)}.");
        foreach (var p in m.Players)
            Event(m, "reveal", $"{p.Name} was {VillageRules.As(p.Role)}{(p.Alive ? "" : " (dead)")}.", p.Seat);
    }

    // =====================================================================================
    // helpers
    // =====================================================================================

    internal static void Event(VillageMatch m, string kind, string text, int? seat = null, int? target = null) =>
        m.Events.Add(new VillageEvent(m.Day, kind, text, seat, target));

    internal static void Note(VillageMatch m, int seat, string text) => m.Notes.Add(new VillageNote(m.Day, seat, text));

    internal static string Who(Villager p) => p.IsHuman ? "you" : p.Name;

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

/// <summary>What the human must do now.</summary>
/// <param name="Kind">kill / heal / guard / watch / track / drunk / shield / ring / potion / bind / confess / speak / vote / shoot / continue</param>
/// <param name="Picks">How many people to choose (2 for the Matchmaker and the Killer on a full moon).</param>
/// <param name="Optional">The skill may be left unused tonight.</param>
public sealed record PendingAction(string Kind, IReadOnlyList<int> Targets, int Picks = 1, bool Optional = false, string? Info = null, bool CanPardon = false);
