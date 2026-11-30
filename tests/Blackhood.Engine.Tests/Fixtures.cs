using Blackhood.Engine.Village;

namespace Blackhood.Engine.Tests;

internal static class Fixtures
{
    public static List<TableGuest> Guests(int count = 13) => Enumerable.Range(1, count).Select(i =>
        new TableGuest($"P{i:00}", $"Guest {i}", $"Title {i}", i * 30, false,
            new Traits(Insight: 1 + i % 5, Calculation: 1 + (i + 1) % 5, Cunning: 1 + (i + 2) % 5, Charisma: 1 + (i + 3) % 5,
                Composure: 1 + (i + 4) % 5, Boldness: 1 + (i + 2) % 5, Loyalty: 1 + i % 5, Revenge: 1 + (i + 1) % 5, FearOfLoss: 1 + (i + 3) % 5),
            [new Tell(TellState.Lying, "Spins a coin", true), new Tell(TellState.Afraid, "Looks at the door", false)],
            "Hello.", null, $"Guest {i}.", "Again.", "Ah…", "Spins a coin", "Me? Never.")).ToList();

    /// <summary>A village with a human at seat 0 holding the given role.</summary>
    public static VillageMatch WithHumanRole(VillageRole role, int players = 16, int seed = 1, HostKind? host = HostKind.Reeve)
    {
        for (var s = seed; s < seed + 3000; s++)
        {
            var m = VillageGame.Create("You", s, Guests(), players, host);
            if (m.Players[0].Role == role) return m;
        }
        throw new InvalidOperationException($"No seed gave the human the {role} role.");
    }

    public static Villager Npc(VillageMatch m, VillageRole role) => m.Players.First(p => p.Role == role && !p.IsHuman && p.Alive);

    public static Villager? NpcOrNull(VillageMatch m, VillageRole role) => m.Players.FirstOrDefault(p => p.Role == role && !p.IsHuman && p.Alive);

    /// <summary>Plays the human seat with simple, always-legal moves until the match ends.</summary>
    public static void PlayHuman(VillageMatch m, int maxSteps = 5000)
    {
        for (var i = 0; i < maxSteps && m.Phase != VillagePhase.Finished; i++)
        {
            var pending = VillageView.ForSeat(m, 0).Pending;
            if (pending is null)
            {
                if (!m.Players[0].Alive) { VillageGame.WatchToEnd(m, 0); continue; }
                throw new InvalidOperationException($"Stuck in {m.Phase} with nothing pending.");
            }
            var targets = pending.Targets;
            int? Pick(int k) => targets.Count == 0 ? null : targets[(i + k) % targets.Count];
            switch (pending.Kind)
            {
                case "ring": VillageGame.NightAct(m, 0, i % 2 == 0 ? 0 : null); break;
                case "kill" or "heal" or "guard" or "watch" or "track" or "drunk" or "shield" or "potion" or "bind":
                    var a = Pick(0);
                    var b = pending.Picks == 2 ? targets.First(t => t != a) : (int?)null;
                    VillageGame.NightAct(m, 0, pending.Optional && i % 3 == 0 ? null : a, b);
                    break;
                case "confess": VillageGame.Confess(m, 0, Pick(0)!.Value); break;
                case "continue": VillageGame.Continue(m, 0); break;
                case "shoot": VillageGame.HunterShoot(m, 0, Pick(0)!.Value); break;
                case "speak":
                    if (m.Players[0].Role == VillageRole.Monk) VillageGame.Speak(m, 0, StatementKind.Silent);
                    else switch (i % 4)
                    {
                        case 0: VillageGame.Speak(m, 0, StatementKind.Silent); break;
                        case 1: VillageGame.Speak(m, 0, StatementKind.Accuse, Pick(0)); break;
                        case 2: VillageGame.Speak(m, 0, StatementKind.ClaimRole, role: VillageRole.Villager); break;
                        default: VillageGame.Speak(m, 0, StatementKind.Saw, Pick(0), target2: Pick(1) == Pick(0) ? 0 : Pick(1)); break;
                    }
                    break;
                case "vote": VillageGame.CastVote(m, 0, Pick(0)!.Value); break;
                default: throw new InvalidOperationException(pending.Kind);
            }
        }
    }
}
