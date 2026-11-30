namespace Blackhood.Engine.Village;

/// <summary>
/// How the villagers think. Every NPC keeps its own belief of who the Killer is, fed only by
/// what that seat could know: accusations weighted by the speaker's credibility, claims and
/// revelations (and contradictions with what it knows for certain), night findings, the
/// host's clues, who died after accusing whom, and the tells of a nervous liar. Character
/// traits bend every choice. The Killer plays to survive: kills the dangerous, deflects,
/// lies about their role and rides the crowd.
/// </summary>
public static class VillageAi
{
    // =====================================================================================
    // beliefs
    // =====================================================================================

    public static void Init(VillageMatch m)
    {
        foreach (var p in m.Players)
        {
            p.Suspicion = m.Players.Select(_ => 0.7 + m.Rng.NextDouble() * 0.6).ToArray();
            p.Suspicion[p.Seat] = 0;
        }
    }

    /// <summary>How much <paramref name="p"/> believes <paramref name="t"/> is the Killer.</summary>
    public static double Score(VillageMatch m, Villager p, Villager t)
    {
        if (t == p || !t.Alive) return double.NegativeInfinity;
        if (p.Known.TryGetValue(t.Seat, out var role)) return role == VillageRole.Killer ? 100 : 0.02;
        return p.Suspicion[t.Seat];
    }

    public static bool Trusts(VillageMatch m, Villager p, Villager t) => Score(m, p, t) <= 0.35;

    private static double Credibility(Villager listener, Villager speaker)
    {
        if (listener == speaker) return 1;
        if (listener.Known.TryGetValue(speaker.Seat, out var r)) return r == VillageRole.Killer ? -0.5 : 1.6;
        return 1 / (1 + Math.Max(0, listener.Suspicion[speaker.Seat] - 1));
    }

    /// <summary>Everyone weighs the same words a little differently.</summary>
    private static void Bump(Villager l, int seat, double by)
    {
        var jitter = 0.4 + ((l.Seat * 7919 + seat * 104729 + l.Suspicion.Length * 31 + (int)(l.Suspicion[seat] * 1000)) % 1000) / 1000.0 * 1.2;
        l.Suspicion[seat] = Math.Clamp(l.Suspicion[seat] + by * jitter, 0.02, 100);
    }

    private static void Liar(Villager l, int seat) => l.Suspicion[seat] = 100;

    /// <summary>NPCs who reason about the Killer. The Killer "reasons" too — to pass for an honest villager.</summary>
    private static IEnumerable<Villager> Thinkers(VillageMatch m, Villager? except = null) =>
        m.Living.Where(l => !l.IsHuman && l != except);

    public static void OnWitness(VillageMatch m, Villager witness, List<int> three)
    {
        foreach (var t in three) witness.Suspicion[t] += 0.2;
    }

    public static void OnKnown(VillageMatch m, Villager knower, int seat, VillageRole role)
    {
        // A dead person's true role can expose a living liar who claimed it.
        if (!m.Players[seat].Alive && VillageRules.Unique(role))
            foreach (var o in m.Living.Where(o => o != knower && o.ClaimedRole == role)) Liar(knower, o.Seat);
    }

    public static void OnSeen(VillageMatch m, Villager watcher, int subject, List<int> seen, bool beggar)
    {
        if (beggar)
        {
            var house = m.Players[subject];
            var attacked = !house.Alive && house.DiedDay == m.Day || (m.LastDawn is null && !house.Alive);
            foreach (var s in seen)
            {
                if (!house.Alive) { Bump(watcher, s, 3); watcher.Leads.Add([m.Day, s, subject]); }
                else Bump(watcher, s, 0.3);
            }
        }
        else
        {
            foreach (var h in seen)
                if (!m.Players[h].Alive) { Bump(watcher, subject, 3); watcher.Leads.Add([m.Day, subject, h]); }
                else Bump(watcher, subject, 0.15);
        }
    }

    public static void OnClue(VillageMatch m, string feature, string value)
    {
        foreach (var l in Thinkers(m))
        {
            var sharp = l.Traits.Insight / 3.0;
            foreach (var t in m.Living.Where(t => t != l))
                Bump(l, t.Seat, t.Look.Get(feature) == value ? 0.07 * sharp : -0.05 * sharp);
        }
    }

    public static void OnStatement(VillageMatch m, Statement st)
    {
        var s = m.Players[st.Speaker];
        foreach (var l in Thinkers(m, s))
        {
            var c = Credibility(l, s);
            switch (st.Kind)
            {
                case StatementKind.Accuse:
                case StatementKind.Agree:
                    if (st.Target == l.Seat) Bump(l, s.Seat, 0.15 + l.Traits.Revenge * 0.03);
                    else Bump(l, st.Target!.Value, (st.Kind == StatementKind.Agree ? 0.1 : 0.18) * c);
                    break;

                case StatementKind.Defend:
                    if (st.Target != l.Seat) Bump(l, st.Target!.Value, -0.15 * c);
                    break;

                case StatementKind.ClaimRole when st.Role is { } r:
                    if (r == VillageRole.Monk) { Bump(l, s.Seat, 1.5); break; }           // a Monk does not speak
                    if (!VillageRules.Unique(r)) break;
                    if (l.Role == r) { Liar(l, s.Seat); break; }                         // that is MY role
                    if (l.Known.Any(k => k.Key != s.Seat && k.Value == r)) { Liar(l, s.Seat); break; }
                    if (l.Known.TryGetValue(s.Seat, out var known) && known != r && known != VillageRole.Killer) break;
                    foreach (var o in m.Living.Where(o => o != s && o != l && o.ClaimedRole == r))
                    {
                        Bump(l, o.Seat, 0.6);
                        Bump(l, s.Seat, 0.6);
                    }
                    break;

                case StatementKind.Reveal when st.Target is { } t && st.Role is { } role:
                    if (l.Role == VillageRole.Confessor) { Liar(l, s.Seat); break; }    // I am the Confessor
                    if (t == l.Seat) { if (role != l.Role) Liar(l, s.Seat); else Bump(l, s.Seat, -0.6); break; }
                    if (l.Known.TryGetValue(t, out var truth)) { if (truth != role) Liar(l, s.Seat); else Bump(l, s.Seat, -0.6); break; }
                    var rivals = m.Living.Where(o => o != s && o.ClaimedRole == VillageRole.Confessor).ToList();
                    if (rivals.Count > 0)
                    {
                        // Two "Confessors": one of them lies.
                        foreach (var o in rivals.Where(o => o != l)) Bump(l, o.Seat, 0.7);
                        Bump(l, s.Seat, 0.7);
                        c *= 0.6;
                        // …so the first word no longer counts in full either.
                        foreach (var old in m.Today.Where(x => x != st && x.Kind == StatementKind.Reveal && x.Role == VillageRole.Killer && rivals.Any(r => r.Seat == x.Speaker) && x.Target is { } ot && ot != l.Seat))
                            Bump(l, old.Target!.Value, -0.8);
                    }
                    if (role == VillageRole.Killer) Bump(l, t, 0.8 * c);
                    else if (c >= 1) l.Suspicion[t] = Math.Min(l.Suspicion[t], 0.25);
                    else Bump(l, t, -0.8 * c);
                    break;

                case StatementKind.Saw when st.Target is { } x && st.Target2 is { } y:
                    if (x == l.Seat)
                    {
                        var went = m.Night.TryGetValue(l.Seat, out var mine) && (mine.Target == y || mine.Target2 == y);
                        if (!went) Liar(l, s.Seat);
                        break;
                    }
                    var victim = m.Players[y];
                    Bump(l, x, (!victim.Alive && victim.DiedDay == m.Day ? 0.6 : 0.2) * c);
                    break;
            }
        }
    }

    public static void OnDeath(VillageMatch m, Villager dead)
    {
        var night = dead.DeathCause is DeathCause.Killed or DeathCause.Poisoned;
        foreach (var l in Thinkers(m))
        {
            foreach (var st in m.Statements.Where(st => st.Speaker == dead.Seat && st.Target is { } t && t != l.Seat && m.Players[t].Alive))
            {
                var t = st.Target!.Value;
                if (!night) continue;
                // Silenced after pointing a finger: the finger was probably right.
                switch (st.Kind)
                {
                    case StatementKind.Accuse or StatementKind.Agree: Bump(l, t, 0.4); break;
                    case StatementKind.Saw: Bump(l, t, 1.2); break;
                    case StatementKind.Reveal when st.Role == VillageRole.Killer: Bump(l, t, 2.0); break;
                    case StatementKind.Reveal: l.Suspicion[t] = Math.Min(l.Suspicion[t], 0.3); break;
                }
            }

            if (dead.DeathCause == DeathCause.Hanged && dead.Role != VillageRole.Killer)
            {
                // They hanged an innocent: who pushed for it?
                foreach (var (voter, target) in m.Votes)
                    if (target == dead.Seat && voter != l.Seat && m.Players[voter].Alive) Bump(l, voter, 0.04);
                foreach (var st in m.Today.Where(st => st.Target == dead.Seat && st.Kind == StatementKind.Accuse && st.Speaker != l.Seat))
                    Bump(l, st.Speaker, 0.1);
            }
        }
    }

    public static void OnVerdict(VillageMatch m, List<int> hanged) { }

    // =====================================================================================
    // the night
    // =====================================================================================

    /// <summary>How dangerous someone looks to the Killer — public facts only.</summary>
    private static double Threat(VillageMatch m, Villager killer, Villager t)
    {
        var threat = t.ClaimedRole switch
        {
            VillageRole.Confessor => 4.0,
            VillageRole.Gravedigger or VillageRole.Beggar or VillageRole.Tracker or VillageRole.Witness => 2.5,
            VillageRole.Healer or VillageRole.Watchman => 1.5,
            VillageRole.Mayor => 1.5,
            _ => 0,
        };
        if (t.Role == VillageRole.Mayor && m.MayorRevealed) threat += 1.5;
        foreach (var st in m.Statements.Where(st => st.Speaker == t.Seat && st.Target == killer.Seat))
            threat += st.Kind switch
            {
                StatementKind.Reveal when st.Role == VillageRole.Killer => 4,
                StatementKind.Saw => 3,
                StatementKind.Accuse or StatementKind.Agree => 0.3,
                StatementKind.Defend => -1,
                _ => 0,
            };
        return threat;
    }

    public static NightChoice KillerChoice(VillageMatch m, Villager killer)
    {
        var rng = m.Rng;
        var noise = 1.4 - killer.Traits.Calculation * 0.15;
        var picks = m.Living.Where(t => t != killer && t.PoisonDueNight is null)
            .OrderByDescending(t => Threat(m, killer, t) + rng.NextDouble() * noise * 2).Select(t => t.Seat).ToList();
        if (picks.Count == 0) picks = m.Living.Where(t => t != killer).Select(t => t.Seat).ToList();
        return m.Event == TownEvent.FullMoon && picks.Count > 1 ? new NightChoice(picks[0], picks[1]) : new NightChoice(picks[0]);
    }

    public static void NightActions(VillageMatch m)
    {
        var rng = m.Rng;
        foreach (var p in m.Living.Where(p => !p.IsHuman).ToList())
        {
            if (m.Night.ContainsKey(p.Seat)) continue;
            if (p.Role == VillageRole.Killer)
            {
                if (!m.KillerWounded && m.Event is not (TownEvent.Feast or TownEvent.Blizzard)) m.Night[p.Seat] = KillerChoice(m, p);
                continue;
            }
            if (m.PowersLost) continue;
            var t = p.Traits;
            var others = m.Living.Where(o => o != p).ToList();
            if (others.Count == 0) continue;
            Villager Trusted(IEnumerable<Villager> pool) =>
                pool.OrderBy(o => Score(m, p, o) - (o.ClaimedRole == VillageRole.Confessor ? 1 : 0) + rng.NextDouble() * 0.6).First();
            Villager Suspect() => others.OrderByDescending(o => Score(m, p, o) + rng.NextDouble() * 0.3).First();
            var confessor = others.FirstOrDefault(o => o.ClaimedRole == VillageRole.Confessor && Trusts(m, p, o));

            switch (p.Role)
            {
                case VillageRole.Healer:
                    var options = m.Living.Where(o => o.Seat != p.LastHealed).ToList();
                    if (options.Count == 0) break;
                    var heal = confessor is not null && confessor.Seat != p.LastHealed && rng.Chance(0.6) ? confessor
                        : p.Seat != p.LastHealed && rng.Chance(0.15 + t.FearOfLoss * 0.05) ? p
                        : Trusted(options.Where(o => o != p).DefaultIfEmpty(p));
                    m.Night[p.Seat] = new NightChoice(heal.Seat);
                    p.LastHealed = heal.Seat;
                    break;
                case VillageRole.Watchman:
                    m.Night[p.Seat] = new NightChoice((confessor ?? Trusted(others)).Seat);
                    break;
                case VillageRole.Beggar:
                    var house = confessor ?? others.OrderByDescending(o => (o.ClaimedRole is not null ? 1.5 : 0) + AccusationsBy(m, o) * 0.5 + rng.NextDouble() * 2).First();
                    m.Night[p.Seat] = new NightChoice(house.Seat);
                    break;
                case VillageRole.Tracker:
                case VillageRole.Innkeeper:
                    m.Night[p.Seat] = new NightChoice(Suspect().Seat);
                    break;
                case VillageRole.Blacksmith when !p.AbilityUsed:
                    if (confessor is not null && rng.Chance(0.5)) m.Night[p.Seat] = new NightChoice(confessor.Seat);
                    else if (m.Day >= 3 && rng.Chance(0.25)) m.Night[p.Seat] = new NightChoice(Trusted(others).Seat);
                    break;
                case VillageRole.Bellringer when !p.AbilityUsed:
                    if (m.Day >= 2 && rng.Chance(0.15)) m.Night[p.Seat] = new NightChoice(p.Seat);
                    break;
                case VillageRole.Matchmaker when m.Day == 1 && !p.AbilityUsed && others.Count >= 2:
                    var two = others.OrderBy(_ => rng.NextDouble()).Take(2).ToList();
                    m.Night[p.Seat] = new NightChoice(two[0].Seat, two[1].Seat);
                    break;
                case VillageRole.Herbalist when !p.AbilityUsed:
                    var killer = m.Killer;
                    if (killer is not null && m.Night.TryGetValue(killer.Seat, out var kc) && kc.Target is { } victim
                        && m.Players[victim].Alive && Score(m, p, m.Players[victim]) <= 1.2 && rng.Chance(0.6))
                        m.Night[p.Seat] = new NightChoice(victim);
                    break;
            }
        }
    }

    private static int AccusationsBy(VillageMatch m, Villager o) =>
        m.Statements.Count(st => st.Speaker == o.Seat && st.Kind is StatementKind.Accuse or StatementKind.Agree or StatementKind.Reveal or StatementKind.Saw);

    public static int? ConfessTarget(VillageMatch m, Villager c)
    {
        var pool = m.Living.Where(o => o != c && !c.Known.ContainsKey(o.Seat)).ToList();
        return pool.Count == 0 ? null : pool.OrderByDescending(o => Score(m, c, o) + m.Rng.NextDouble() * 0.4).First().Seat;
    }

    public static int HunterTarget(VillageMatch m, Villager hunter)
    {
        if (hunter.Role == VillageRole.Killer || hunter.IsHuman)
            return m.Living.Where(p => p != hunter).OrderBy(_ => m.Rng.NextDouble()).First().Seat;
        return m.Living.Where(p => p != hunter)
            .OrderByDescending(p => Score(m, hunter, p) + m.Rng.NextDouble() * (5.0 - hunter.Traits.Insight * 0.5)).First().Seat;
    }

    // =====================================================================================
    // the day
    // =====================================================================================

    private static int AccusationsOn(VillageMatch m, int seat) =>
        m.Today.Count(st => st.Target == seat && (st.Kind is StatementKind.Accuse or StatementKind.Agree or StatementKind.Saw || (st.Kind == StatementKind.Reveal && st.Role == VillageRole.Killer)));

    private static bool Said(VillageMatch m, Villager p, StatementKind kind, int? target) =>
        m.Statements.Any(st => st.Speaker == p.Seat && st.Kind == kind && st.Target == target);

    public static void Speak(VillageMatch m, Villager p)
    {
        if (p.Role == VillageRole.Monk && !m.PowersLost) { VillageGame.Say(m, p, StatementKind.Silent, null, null, null); return; }
        if (p.Role == VillageRole.Killer) SpeakAsKiller(m, p);
        else SpeakAsVillager(m, p);
    }

    private static void SpeakAsVillager(VillageMatch m, Villager p)
    {
        var t = p.Traits;
        var rng = m.Rng;
        var onMe = AccusationsOn(m, p.Seat);
        var others = m.Living.Where(o => o != p).ToList();
        if (others.Count == 0) { VillageGame.Say(m, p, StatementKind.Silent, null, null, null); return; }

        // I know who it is.
        var known = p.Role == VillageRole.Killer ? null : p.Known.Where(k => k.Value == VillageRole.Killer && m.Players[k.Key].Alive).Select(k => (int?)k.Key).FirstOrDefault();
        if (known is { } kk && p.Role == VillageRole.Confessor && !Said(m, p, StatementKind.Reveal, kk))
        {
            VillageGame.Say(m, p, StatementKind.Reveal, kk, null, VillageRole.Killer);
            return;
        }
        var lead = p.Leads.LastOrDefault(l => m.Players[l[1]].Alive && l[0] >= m.Day - 1);
        if (lead is not null && !Said(m, p, StatementKind.Saw, lead[1]) && rng.Chance(0.6 + t.Boldness * 0.08))
        {
            VillageGame.Say(m, p, StatementKind.Saw, lead[1], lead[2], null);
            return;
        }

        // The Confessor may vouch for someone (and so reveal themself).
        if (p.Role == VillageRole.Confessor && p.Known.Count > 0 && (onMe >= 2 || (m.Day >= 2 && rng.Chance(0.12 + t.Boldness * 0.04))))
        {
            var clean = p.Known.Where(k => m.Players[k.Key].Alive && !Said(m, p, StatementKind.Reveal, k.Key)).Select(k => (int?)k.Key).LastOrDefault();
            if (clean is { } c) { VillageGame.Say(m, p, StatementKind.Reveal, c, null, p.Known[c]); return; }
        }

        if (p.Role == VillageRole.Mayor && !m.MayorRevealed && m.Day >= 2 && rng.Chance(t.Boldness * 0.06))
        {
            VillageGame.Say(m, p, StatementKind.ClaimRole, null, null, VillageRole.Mayor);
            return;
        }

        // Under pressure: say who I am.
        if (onMe >= 2 && p.ClaimedRole is null && rng.Chance(0.25 + (6 - t.Composure) * 0.08))
        {
            VillageGame.Say(m, p, StatementKind.ClaimRole, null, null, p.Role == VillageRole.Apprentice ? VillageRole.Apprentice : p.Role);
            return;
        }

        // Stand up for someone I trust.
        var friend = others.Where(o => AccusationsOn(m, o.Seat) > 0 && (Trusts(m, p, o) || p.Known.ContainsKey(o.Seat) && p.Known[o.Seat] != VillageRole.Killer))
            .OrderBy(o => Score(m, p, o)).FirstOrDefault();
        if (friend is not null && rng.Chance(0.2 + t.Loyalty * 0.1))
        {
            VillageGame.Say(m, p, StatementKind.Defend, friend.Seat, null, null);
            return;
        }

        var top = others.OrderByDescending(o => Score(m, p, o) + rng.NextDouble() * 0.05).First();
        var average = others.Average(o => Math.Min(5, Score(m, p, o)));
        if ((Score(m, p, top) >= average + 0.7 || Score(m, p, top) >= 50) && rng.Chance(0.45 + t.Charisma * 0.05 + t.Boldness * 0.04))
        {
            VillageGame.Say(m, p, AccusationsOn(m, top.Seat) > 0 ? StatementKind.Agree : StatementKind.Accuse, top.Seat, null, null);
            return;
        }

        if (onMe > 0 && rng.Chance(t.Revenge * 0.1))
        {
            var accuser = m.Today.Where(st => st.Target == p.Seat && st.Kind is StatementKind.Accuse or StatementKind.Agree).Select(st => m.Players[st.Speaker]).LastOrDefault(a => a.Alive);
            if (accuser is not null) { VillageGame.Say(m, p, StatementKind.Accuse, accuser.Seat, null, null); return; }
        }

        VillageGame.Say(m, p, StatementKind.Silent, null, null, null);
    }

    private static void SpeakAsKiller(VillageMatch m, Villager p)
    {
        var t = p.Traits;
        var rng = m.Rng;
        var others = m.Living.Where(o => o != p).ToList();
        if (others.Count == 0) { VillageGame.Say(m, p, StatementKind.Silent, null, null, null); return; }
        var onMe = AccusationsOn(m, p.Seat);

        // Exposed by a "Confessor" or a witness: strike back with a lie of my own.
        var exposer = m.Today.Where(st => st.Target == p.Seat && (st.Kind == StatementKind.Saw || st.Kind == StatementKind.Reveal && st.Role == VillageRole.Killer))
            .Select(st => m.Players[st.Speaker]).LastOrDefault(s => s.Alive);
        if (exposer is not null)
        {
            var victim = m.LastDawn?.Dead.LastOrDefault(d => d != exposer.Seat) ?? -1;
            var bySaw = m.Today.Any(st => st.Target == p.Seat && st.Speaker == exposer.Seat && st.Kind == StatementKind.Saw);
            if (bySaw && victim >= 0 && rng.Chance(0.4 + t.Cunning * 0.08))
            {
                VillageGame.Say(m, p, StatementKind.Saw, exposer.Seat, victim, null);
                return;
            }
            if (p.ClaimedRole is null or VillageRole.Confessor && rng.Chance(0.55 + t.Cunning * 0.08))
            {
                VillageGame.Say(m, p, StatementKind.Reveal, exposer.Seat, null, VillageRole.Killer);
                return;
            }
            if (p.ClaimedRole is null && rng.Chance(0.5))
            {
                VillageGame.Say(m, p, StatementKind.ClaimRole, null, null, PlausibleRole(m, p));
                return;
            }
            VillageGame.Say(m, p, StatementKind.Accuse, exposer.Seat, null, null);
            return;
        }

        if (onMe >= 2)
        {
            if (p.ClaimedRole is null && rng.Chance(0.5))
            {
                VillageGame.Say(m, p, StatementKind.ClaimRole, null, null, PlausibleRole(m, p));
                return;
            }
            var accuser = m.Today.Where(st => st.Target == p.Seat && st.Kind is StatementKind.Accuse or StatementKind.Agree).Select(st => m.Players[st.Speaker]).LastOrDefault(a => a.Alive);
            if (accuser is not null && rng.Chance(0.2 + t.Revenge * 0.04))
            {
                VillageGame.Say(m, p, StatementKind.Accuse, accuser.Seat, null, null);
                return;
            }
        }

        // A false Confessor, while nobody has claimed it.
        if (m.Day >= 2 && p.ClaimedRole is null && t.Cunning >= 4 && !m.Players.Any(o => o.ClaimedRole == VillageRole.Confessor) && rng.Chance(0.12))
        {
            var mark = others.OrderByDescending(o => Threat(m, p, o) + rng.NextDouble()).First();
            VillageGame.Say(m, p, StatementKind.Reveal, mark.Seat, null, VillageRole.Killer);
            return;
        }

        // Otherwise: talk exactly like an honest villager would.
        SpeakAsVillager(m, p);
    }

    /// <summary>A role the Killer can claim without being contradicted at once.</summary>
    private static VillageRole PlausibleRole(VillageMatch m, Villager p)
    {
        VillageRole[] options = [VillageRole.Villager, VillageRole.Villager, VillageRole.Villager, VillageRole.Knight, VillageRole.Bellringer];
        var free = options.Where(r => !VillageRules.Unique(r) || !m.Players.Any(o => o.ClaimedRole == r)).ToList();
        return free.Count == 0 ? VillageRole.Villager : m.Rng.Pick(free);
    }

    public static int Vote(VillageMatch m, Villager p)
    {
        var rng = m.Rng;
        var others = m.Living.Where(o => o != p).ToList();
        if (others.Count == 0) return -1;

        // Everyone — the Killer included, to blend in — votes for whoever worries them most.
        return others.OrderByDescending(o => Score(m, p, o) + rng.NextDouble() * (0.7 - p.Traits.Insight * 0.1)).First().Seat;
    }

    // =====================================================================================
    // words and tells
    // =====================================================================================

    public static string Phrase(VillageMatch m, Villager p, StatementKind kind, Villager? t, Villager? t2, VillageRole? role)
    {
        string N(Villager? v) => v is null ? "" : v.IsHuman ? "the newcomer" : v.Name;
        var name = N(t);
        string[] options = kind switch
        {
            StatementKind.Accuse =>
            [
                $"I accuse {name}.",
                $"Watch {name}. Something about them is wrong.",
                $"{name} has not said one honest word since the snow fell.",
                $"Where was {name} last night? I want an answer.",
            ],
            StatementKind.Agree =>
            [
                $"I agree. It's {name}.",
                $"I've thought the same about {name}.",
                $"Yes — {name}. I'd swear to it.",
            ],
            StatementKind.Defend =>
            [
                $"{name} is no killer. I'd stake my life on it.",
                $"Leave {name} alone. You're chasing the wrong shadow.",
                $"I've known {name} long enough. Not them.",
            ],
            StatementKind.ClaimRole => role == VillageRole.Villager
                ? ["I'm nobody. A plain villager. That's the truth.", "I have no gifts. I'm just a villager."]
                : [$"Enough. I am {VillageRules.As(role ?? VillageRole.Villager)}.", $"Listen to me: I am {VillageRules.As(role ?? VillageRole.Villager)}."],
            StatementKind.Reveal => role == VillageRole.Killer
                ? [$"I am the Confessor. {name} confessed to me — {name} is the Killer!", $"Hear me: I am the Confessor, and {name} is the one killing us."]
                : [$"I am the Confessor. {name} confessed to me: they are {VillageRules.As(role ?? VillageRole.Villager)}.", $"I am the Confessor — {name} is {VillageRules.As(role ?? VillageRole.Villager)}, I'd swear on it."],
            StatementKind.Saw => [$"Last night I saw {name} at {N(t2)}'s door.", $"I was out in the cold last night. {name} went into {N(t2)}'s house."],
            _ => [""],
        };
        var said = options[m.Rng.Next(options.Length)];
        return said.Length > 0 ? char.ToUpperInvariant(said[0]) + said[1..] : said;
    }

    /// <summary>A lying Killer may betray themself with a gesture; the village sees it, never why.</summary>
    public static void MaybeShowTell(VillageMatch m, Villager p, Statement st)
    {
        if (p.IsHuman || p.Guest is null || st.Kind == StatementKind.Silent) return;
        var tell = p.Guest.Tells.FirstOrDefault(x => x.State is TellState.Lying or TellState.PlanningBetrayal);
        if (tell is null) return;

        var lie = p.Role == VillageRole.Killer && st.Kind != StatementKind.Defend;
        var show = lie
            ? m.Rng.Chance((6 - p.Traits.Composure) * 0.04)
            : tell.Fakeable && p.Traits.Cunning >= 4 && m.Rng.Chance(0.04);
        if (!show) return;

        var d = tell.Description.Trim().TrimEnd('.');
        VillageGame.Event(m, "tell", $"{p.Name} {char.ToLowerInvariant(d[0])}{d[1..]}.", p.Seat);
        foreach (var l in Thinkers(m, p)) Bump(l, p.Seat, 0.3 * l.Traits.Insight / 3.0);
    }
}
