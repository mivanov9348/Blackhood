using Blackhood.Engine.Village;

namespace Blackhood.Engine.Tests;

internal static class Fixtures
{
    public static List<TableGuest> Guests(int count = 12) => Enumerable.Range(1, count).Select(i =>
        new TableGuest($"P{i:00}", $"Guest {i}", $"Title {i}", i * 30, false,
            new Traits(Insight: 1 + i % 5, Calculation: 1 + (i + 1) % 5, Cunning: 1 + (i + 2) % 5, Charisma: 1 + (i + 3) % 5,
                Composure: 1 + (i + 4) % 5, Boldness: 1 + (i + 2) % 5, Loyalty: 1 + i % 5, Revenge: 1 + (i + 1) % 5, FearOfLoss: 1 + (i + 3) % 5),
            [new Tell(TellState.Lying, "Spins a coin", true), new Tell(TellState.Afraid, "Looks at the door", false)],
            "Hello.", null, $"Guest {i}.", "Again.", "Ah…", "Spins a coin", "Me? Never.")).ToList();

    /// <summary>A village with a human at seat 0 holding the given role.</summary>
    public static VillageMatch WithHumanRole(VillageRole role, int players = 9, int seed = 1)
    {
        for (var s = seed; s < seed + 500; s++)
        {
            var m = VillageGame.Create("You", s, Guests(), players);
            if (m.Players[0].Role == role) return m;
        }
        throw new InvalidOperationException($"No seed gave the human the {role} role.");
    }

    public static int Seat(VillageMatch m, VillageRole role, bool npc = true) =>
        m.Players.First(p => p.Role == role && (!npc || !p.IsHuman) && p.Alive).Seat;

    /// <summary>Plays the human seat with simple, always-legal moves until the match ends.</summary>
    public static void PlayHuman(VillageMatch m, int maxSteps = 2000)
    {
        for (var i = 0; i < maxSteps && m.Phase != VillagePhase.Finished; i++)
        {
            var view = VillageView.ForSeat(m, 0);
            var pending = view.Pending;
            if (pending is null)
            {
                if (!m.Players[0].Alive) { VillageGame.WatchToEnd(m, 0); continue; }
                // A Villager or Hunter at night has nothing to do; the engine should not be waiting.
                throw new InvalidOperationException($"Stuck in {m.Phase} with nothing pending.");
            }
            var target = pending.Targets.Count > 0 ? pending.Targets[i % pending.Targets.Count] : (int?)null;
            switch (pending.Kind)
            {
                case "kill" or "heal" or "investigate": VillageGame.NightAct(m, 0, target); break;
                case "continue": VillageGame.Continue(m, 0); break;
                case "shoot": VillageGame.HunterShoot(m, 0, target!.Value); break;
                case "speak": VillageGame.Speak(m, 0, i % 3 == 0 ? StatementKind.Silent : StatementKind.Accuse, target); break;
                case "vote": VillageGame.CastVote(m, 0, target!.Value); break;
                default: throw new InvalidOperationException(pending.Kind);
            }
        }
    }
}
