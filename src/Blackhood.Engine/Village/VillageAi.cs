namespace Blackhood.Engine.Village;

/// <summary>
/// How the villagers think. Every NPC keeps its own suspicion of everyone else, fed only by
/// what that seat could know: who accused whom and how credible they are, claims and
/// investigations (and contradictions between them), how the dead turned out, votes, and
/// the tells a nervous liar shows. Character traits bend every choice: the bold speak up,
/// the loyal defend, the vengeful strike back, the cunning Hooded lie the best.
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
            p.Suspicion = Enumerable.Repeat(1.0, m.Players.Count).ToArray();
            p.Suspicion[p.Seat] = 0;
            if (p.Role == VillageRole.Hooded)
                foreach (var h in m.Players.Where(x => x.Role == VillageRole.Hooded)) p.Checked[h.Seat] = true;
        }
    }

    /// <summary>How much <paramref name="p"/> believes <paramref name="t"/> wears the hood.</summary>
    public static double Score(VillageMatch m, Villager p, Villager t)
    {
        if (t == p || !t.Alive) return double.NegativeInfinity;
        if (p.Checked.TryGetValue(t.Seat, out var hooded)) return hooded ? 100 : 0.05;
        return p.Suspicion[t.Seat];
    }

    private static double Credibility(Villager listener, Villager speaker)
    {
        if (listener == speaker) return 1;
        if (listener.Checked.TryGetValue(speaker.Seat, out var h)) return h ? -0.5 : 1.5;
        return 1 / (1 + Math.Max(0, listener.Suspicion[speaker.Seat] - 1));
    }

    private static void Bump(Villager l, int seat, double by) =>
        l.Suspicion[seat] = Math.Clamp(l.Suspicion[seat] + by, 0.05, 100);

    private static IEnumerable<Villager> Listeners(VillageMatch m, Villager except) =>
        m.Living.Where(l => !l.IsHuman && l != except && l.Role != VillageRole.Hooded);

    public static void OnStatement(VillageMatch m, Statement st)
    {
        var s = m.Players[st.Speaker];
        foreach (var l in Listeners(m, s))
        {
            var c = Credibility(l, s);
            switch (st.Kind)
            {
                case StatementKind.Accuse:
                case StatementKind.Agree:
                    if (st.Target == l.Seat) Bump(l, s.Seat, 0.25 + l.Traits.Revenge * 0.05); // you accuse me? I know I'm innocent
                    else Bump(l, st.Target!.Value, 0.25 * c);
                    break;
                case StatementKind.Defend:
                    if (st.Target != l.Seat) Bump(l, st.Target!.Value, -0.15 * c);
                    break;
                case StatementKind.ClaimRole:
                case StatementKind.Investigation:
                    if (st.Role is { } claimed)
                    {
                        if (l.Role == claimed && claimed != VillageRole.Villager) l.Suspicion[s.Seat] = 100; // I am that role — you lie
                        else if (claimed == VillageRole.Inquisitor &&
                                 m.Players.Any(o => o != s && o.ClaimedRole == VillageRole.Inquisitor && o.Alive))
                        {
                            // two "Inquisitors": at least one lies
                            foreach (var o in m.Players.Where(o => o.ClaimedRole == VillageRole.Inquisitor && o.Alive && o != l))
                                Bump(l, o.Seat, 0.6);
                        }
                    }
                    if (st.Kind == StatementKind.Investigation && st.Target is { } t && st.Hooded is { } h)
                    {
                        if (t == l.Seat) { if (h) l.Suspicion[s.Seat] = 100; else Bump(l, s.Seat, -0.3); }
                        else if (l.Checked.TryGetValue(t, out var known) && known != h) l.Suspicion[s.Seat] = 100;
                        else Bump(l, t, (h ? 0.9 : -0.5) * c);
                    }
                    break;
            }
        }
    }

    public static void OnChecked(VillageMatch m, Villager inquisitor, int target, bool hooded) { }

    public static void OnDeath(VillageMatch m, Villager dead)
    {
        var wasHooded = dead.Role == VillageRole.Hooded;
        foreach (var l in m.Living.Where(l => !l.IsHuman && l.Role != VillageRole.Hooded))
        {
            foreach (var st in m.Statements.Where(st => st.Target == dead.Seat && st.Speaker != l.Seat))
            {
                var s = st.Speaker;
                switch (st.Kind)
                {
                    case StatementKind.Defend when wasHooded: Bump(l, s, 0.4); break;
                    case StatementKind.Accuse or StatementKind.Agree when wasHooded: Bump(l, s, -0.3); break;
                    case StatementKind.Accuse or StatementKind.Agree: Bump(l, s, 0.2); break;
                    case StatementKind.Investigation when st.Hooded == wasHooded: Bump(l, s, -0.8); break;   // the claim held up
                    case StatementKind.Investigation: l.Suspicion[s] = Math.Max(l.Suspicion[s], 3); break; // a false "inquiry"
                }
            }

            // A dead real Inquisitor exposes anyone else who claimed it.
            if (dead.Role == VillageRole.Inquisitor)
                foreach (var o in m.Living.Where(o => o.ClaimedRole == VillageRole.Inquisitor && o != l))
                    l.Suspicion[o.Seat] = 100;

            // Hanging an innocent: whoever voted for it looks worse.
            if (dead.DeathCause == DeathCause.Hanged && !wasHooded)
                foreach (var (voter, target) in m.Votes)
                    if (target == dead.Seat && voter != l.Seat) Bump(l, voter, 0.25);
        }
    }

    public static void OnVerdict(VillageMatch m, int? hanged) { }

    // =====================================================================================
    // the night
    // =====================================================================================

    public static void NightActions(VillageMatch m)
    {
        var rng = m.Rng;

        // The Hooded choose together (an NPC leads unless the human wears the hood and already chose).
        var leader = m.Living.FirstOrDefault(p => p.Role == VillageRole.Hooded && !p.IsHuman);
        if (m.KillTarget is null && leader is not null && !(m.Human is { Alive: true, Role: VillageRole.Hooded }))
        {
            var town = m.Living.Where(p => p.Role != VillageRole.Hooded).ToList();
            if (town.Count > 0)
                m.KillTarget = town.OrderByDescending(t => Threat(m, t) + rng.NextDouble() * (1.2 - leader.Traits.Calculation * 0.15)).First().Seat;
        }

        var healer = m.Living.FirstOrDefault(p => p.Role == VillageRole.Healer && !p.IsHuman);
        if (healer is not null)
        {
            var t = healer.Traits;
            Villager? pick = null;
            var inquisitor = m.Living.FirstOrDefault(p => p.ClaimedRole == VillageRole.Inquisitor && Score(m, healer, p) < 1.5);
            if (inquisitor is not null && inquisitor.Seat != healer.LastHealed && rng.Chance(0.4)) pick = inquisitor;
            else if (healer.Seat != healer.LastHealed && rng.Chance(0.2 + t.FearOfLoss * 0.06)) pick = healer;
            else
            {
                var options = m.Living.Where(p => p.Seat != healer.LastHealed).ToList();
                var weights = options.Select(p => p == healer ? 0.5 : 1 / Math.Max(0.2, Score(m, healer, p))).ToList();
                var i = rng.Weighted(weights);
                if (i >= 0) pick = options[i];
            }
            if (pick is not null) { m.HealTarget = pick.Seat; healer.LastHealed = pick.Seat; }
        }

        var inq = m.Living.FirstOrDefault(p => p.Role == VillageRole.Inquisitor && !p.IsHuman);
        if (inq is not null)
        {
            var unchecked_ = m.Living.Where(p => p != inq && !inq.Checked.ContainsKey(p.Seat)).ToList();
            if (unchecked_.Count > 0)
                m.InvestigateTarget = unchecked_.OrderByDescending(p => Score(m, inq, p) + rng.NextDouble() * 0.3).First().Seat;
        }
    }

    /// <summary>How dangerous a villager looks to the Hooded — public facts only.</summary>
    private static double Threat(VillageMatch m, Villager t)
    {
        var threat = 0.0;
        if (t.ClaimedRole == VillageRole.Inquisitor) threat += 4;
        if (t.ClaimedRole == VillageRole.Healer) threat += 2;
        foreach (var st in m.Statements.Where(st => st.Speaker == t.Seat && st.Target is { } x && m.Players[x].Role == VillageRole.Hooded && m.Players[x].Alive))
            threat += st.Kind == StatementKind.Investigation ? 3 : st.Kind is StatementKind.Accuse or StatementKind.Agree ? 0.8 : 0;
        return threat;
    }

    public static int HunterTarget(VillageMatch m, Villager hunter) =>
        m.Living.Where(p => p != hunter).OrderByDescending(p => Score(m, hunter, p) + m.Rng.NextDouble() * (6.0 - hunter.Traits.Insight * 0.6)).First().Seat;

    // =====================================================================================
    // the day
    // =====================================================================================

    public static void Speak(VillageMatch m, Villager p)
    {
        if (p.Role == VillageRole.Hooded) SpeakAsHooded(m, p);
        else SpeakAsVillager(m, p);
    }

    private static int AccusationsToday(VillageMatch m, int seat) =>
        m.Today.Count(st => st.Target == seat && (st.Kind is StatementKind.Accuse or StatementKind.Agree || (st.Kind == StatementKind.Investigation && st.Hooded == true)));

    private static bool AccusedToday(VillageMatch m, int seat) => AccusationsToday(m, seat) > 0;

    private static void SpeakAsVillager(VillageMatch m, Villager p)
    {
        var t = p.Traits;
        var rng = m.Rng;
        var onMe = AccusationsToday(m, p.Seat);
        var others = m.Living.Where(o => o != p).ToList();

        if (p.Role == VillageRole.Inquisitor)
        {
            var found = p.Checked.Where(kv => kv.Value && m.Players[kv.Key].Alive).Select(kv => kv.Key).Cast<int?>().FirstOrDefault();
            var alreadySaid = found is { } f && m.Statements.Any(st => st.Speaker == p.Seat && st.Target == f && st.Kind == StatementKind.Investigation);
            if (found is { } hood && (!alreadySaid || onMe > 0) && (rng.Chance(0.2 + t.Boldness * 0.08) || onMe > 1))
            {
                VillageGame.Say(m, p, StatementKind.Investigation, hood, VillageRole.Inquisitor, true);
                return;
            }
            if (onMe >= 2 && p.Checked.Keys.Where(k => m.Players[k].Alive).ToList() is { Count: > 0 } clean)
            {
                VillageGame.Say(m, p, StatementKind.Investigation, clean[^1], VillageRole.Inquisitor, p.Checked[clean[^1]]);
                return;
            }
        }
        if (p.Role == VillageRole.Healer && onMe >= 2 && p.ClaimedRole is null && rng.Chance((6 - t.Composure) * 0.12))
        {
            VillageGame.Say(m, p, StatementKind.ClaimRole, null, VillageRole.Healer, null);
            return;
        }
        if (p.Role == VillageRole.Hunter && onMe >= 2 && p.ClaimedRole is null && rng.Chance(0.4))
        {
            VillageGame.Say(m, p, StatementKind.ClaimRole, null, VillageRole.Hunter, null);
            return;
        }

        // Defend someone I trust who is under fire.
        var friend = others.Where(o => AccusedToday(m, o.Seat) && Score(m, p, o) <= 0.45).OrderBy(o => Score(m, p, o)).FirstOrDefault();
        if (friend is not null && rng.Chance(t.Loyalty * 0.12))
        {
            VillageGame.Say(m, p, StatementKind.Defend, friend.Seat, null, null);
            return;
        }

        // Accuse whoever worries me most — if they really stand out.
        var top = others.OrderByDescending(o => Score(m, p, o) + rng.NextDouble() * 0.05).First();
        var average = others.Average(o => Math.Min(5, Score(m, p, o)));
        var speak = 0.45 + t.Charisma * 0.05 + t.Boldness * 0.04;
        if ((Score(m, p, top) >= average + 0.35 || Score(m, p, top) >= 50) && rng.Chance(speak))
        {
            VillageGame.Say(m, p, AccusedToday(m, top.Seat) ? StatementKind.Agree : StatementKind.Accuse, top.Seat, null, null);
            return;
        }

        // Strike back at whoever accused me.
        if (onMe > 0 && rng.Chance(t.Revenge * 0.12))
        {
            var accuser = m.Today.Where(st => st.Target == p.Seat && st.Kind is StatementKind.Accuse or StatementKind.Agree).Select(st => m.Players[st.Speaker]).LastOrDefault(a => a.Alive);
            if (accuser is not null) { VillageGame.Say(m, p, StatementKind.Accuse, accuser.Seat, null, null); return; }
        }

        VillageGame.Say(m, p, StatementKind.Silent, null, null, null);
    }

    private static void SpeakAsHooded(VillageMatch m, Villager p)
    {
        var t = p.Traits;
        var rng = m.Rng;
        var town = m.Living.Where(o => o.Role != VillageRole.Hooded).ToList();
        if (town.Count == 0) { VillageGame.Say(m, p, StatementKind.Silent, null, null, null); return; }

        // Someone "investigated" one of us: answer with a counter-claim.
        var exposer = m.Today.Where(st => st.Kind == StatementKind.Investigation && st.Hooded == true && st.Target is { } x && m.Players[x].Role == VillageRole.Hooded)
            .Select(st => m.Players[st.Speaker]).FirstOrDefault(s => s.Alive && s.Role != VillageRole.Hooded);
        if (exposer is not null && p.ClaimedRole is null && t.Cunning >= 2 && rng.Chance(0.5 + t.Boldness * 0.08))
        {
            VillageGame.Say(m, p, StatementKind.Investigation, exposer.Seat, VillageRole.Inquisitor, true);
            return;
        }

        // Accused? Point the finger back.
        var accuser = m.Today.Where(st => st.Target == p.Seat && st.Kind is StatementKind.Accuse or StatementKind.Agree or StatementKind.Investigation)
            .Select(st => m.Players[st.Speaker]).LastOrDefault(a => a.Alive && a.Role != VillageRole.Hooded);
        if (accuser is not null && rng.Chance(0.5 + t.Revenge * 0.06))
        {
            VillageGame.Say(m, p, StatementKind.Accuse, accuser.Seat, null, null);
            return;
        }

        // A loyal brother under heavy fire.
        var brother = m.Living.Where(o => o.Role == VillageRole.Hooded && o != p && AccusationsToday(m, o.Seat) >= 2).FirstOrDefault();
        if (brother is not null && t.Loyalty >= 4 && rng.Chance(0.3))
        {
            VillageGame.Say(m, p, StatementKind.Defend, brother.Seat, null, null);
            return;
        }

        // A false Inquisitor, while the real one stays hidden.
        if (m.Day >= 2 && p.ClaimedRole is null && t.Cunning >= 3 && !m.Players.Any(o => o.ClaimedRole == VillageRole.Inquisitor) && rng.Chance(0.3))
        {
            var mark = town.OrderByDescending(o => Threat(m, o) + rng.NextDouble()).First();
            VillageGame.Say(m, p, StatementKind.Investigation, mark.Seat, VillageRole.Inquisitor, true);
            return;
        }

        // Ride the crowd: pile onto the villager already under suspicion.
        var crowd = town.OrderByDescending(o => AccusationsToday(m, o.Seat) * 2 + Threat(m, o) + rng.NextDouble()).First();
        if (rng.Chance(0.45 + t.Charisma * 0.05))
        {
            VillageGame.Say(m, p, AccusedToday(m, crowd.Seat) ? StatementKind.Agree : StatementKind.Accuse, crowd.Seat, null, null);
            return;
        }

        VillageGame.Say(m, p, StatementKind.Silent, null, null, null);
    }

    public static int Vote(VillageMatch m, Villager p)
    {
        var rng = m.Rng;
        var others = m.Living.Where(o => o != p).ToList();
        if (others.Count == 0) return -1;

        if (p.Role != VillageRole.Hooded)
            return others.OrderByDescending(o => Score(m, p, o) + rng.NextDouble() * 0.05).First().Seat;

        // The Hooded follow the crowd onto a villager — or, cold-blooded, sacrifice a doomed brother.
        var tally = m.Votes.Where(kv => kv.Value >= 0).GroupBy(kv => kv.Value).ToDictionary(g => g.Key, g => g.Count());
        var leader = tally.OrderByDescending(kv => kv.Value).Select(kv => (int?)kv.Key).FirstOrDefault();
        if (leader is { } l && m.Players[l].Role == VillageRole.Hooded && l != p.Seat && rng.Chance(p.Traits.Cunning * 0.06))
            return l;

        var town = others.Where(o => o.Role != VillageRole.Hooded).ToList();
        return town.OrderByDescending(o => (tally.TryGetValue(o.Seat, out var v) ? v * 2 : 0) + AccusationsToday(m, o.Seat) + Threat(m, o) + rng.NextDouble()).First().Seat;
    }

    // =====================================================================================
    // words and tells
    // =====================================================================================

    public static string Phrase(VillageMatch m, Villager p, StatementKind kind, Villager? t, VillageRole? role, bool? hooded)
    {
        var name = t is null ? "" : t.IsHuman ? "the newcomer" : t.Name;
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
            StatementKind.ClaimRole => [$"Enough. I am {VillageRules.Name(role ?? VillageRole.Villager)}."],
            StatementKind.Investigation => hooded == true
                ? [$"I am the Inquisitor. Last night I questioned {name} — they wear the black hood.", $"Hear me: I am the Inquisitor, and {name} is Hooded."]
                : [$"I am the Inquisitor. I questioned {name} last night. They are clean.", $"I am the Inquisitor — {name} is no Hooded."],
            _ => [""],
        };
        var said = options[m.Rng.Next(options.Length)];
        return said.Length > 0 ? char.ToUpperInvariant(said[0]) + said[1..] : said;
    }

    /// <summary>A Hooded who lies may betray themselves with a gesture; the table sees it, never why.</summary>
    public static void MaybeShowTell(VillageMatch m, Villager p, Statement st)
    {
        if (p.IsHuman || p.Guest is null || st.Kind == StatementKind.Silent) return;
        var tell = p.Guest.Tells.FirstOrDefault(x => x.State is TellState.Lying or TellState.PlanningBetrayal);
        if (tell is null) return;

        var lie = p.Role == VillageRole.Hooded && (st.Kind is StatementKind.ClaimRole or StatementKind.Investigation
            || (st.Kind is StatementKind.Accuse or StatementKind.Agree && st.Target is { } x && m.Players[x].Role != VillageRole.Hooded)
            || (st.Kind == StatementKind.Defend && st.Target is { } y && m.Players[y].Role == VillageRole.Hooded));
        var show = lie
            ? m.Rng.Chance((6 - p.Traits.Composure) * 0.04)
            : tell.Fakeable && p.Traits.Cunning >= 4 && m.Rng.Chance(0.05);
        if (!show) return;

        var d = tell.Description.Trim().TrimEnd('.');
        VillageGame.Event(m, "tell", $"{p.Name} {char.ToLowerInvariant(d[0])}{d[1..]}.", p.Seat);
        foreach (var l in Listeners(m, p)) Bump(l, p.Seat, 0.3 * l.Traits.Insight / 3.0);
    }
}
