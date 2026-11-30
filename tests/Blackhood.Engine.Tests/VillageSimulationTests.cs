using Blackhood.Engine.Village;
using Xunit.Abstractions;

namespace Blackhood.Engine.Tests;

/// <summary>Whole villages of NPCs playing against each other — balance and stability.</summary>
public class VillageSimulationTests(ITestOutputHelper output)
{
    [Theory]
    [InlineData(8)]
    [InlineData(12)]
    [InlineData(16)]
    [InlineData(20)]
    public void Npc_villages_finish_with_a_fair_balance(int players)
    {
        const int games = 500;
        var killerDeath = new int[16]; var causes = new Dictionary<string,int>(); int killerWins = 0, days = 0, clues = 0, events = 0, saves = 0, reveals = 0, wrongHangs = 0;
        var byHost = new Dictionary<HostKind, (int Games, int Killer)>();
        for (var s = 0; s < games; s++)
        {
            var m = VillageGame.Create(null, 5000 + s, Fixtures.Guests(), players);
            Assert.Equal(VillagePhase.Finished, m.Phase);
            if (m.Winner == Team.Killer) killerWins++;
            if (m.Killer!.DiedDay is { } kd) { killerDeath[Math.Min(15, kd)]++; var c = m.Killer.DeathCause.ToString(); causes[c] = causes.GetValueOrDefault(c) + 1; }
            var h = byHost.GetValueOrDefault(m.Host);
            byHost[m.Host] = (h.Games + 1, h.Killer + (m.Winner == Team.Killer ? 1 : 0));
            days += m.Day;
            clues += m.CluesGiven.Count;
            events += m.Events.Count(e => e.Kind == "event");
            saves += m.Events.Count(e => e.Kind == "dawn" && e.Text.Contains("survived"));
            reveals += m.Statements.Count(st => st.Kind == StatementKind.Reveal);
            wrongHangs += m.Players.Count(p => p.DeathCause == DeathCause.Hanged && p.Role != VillageRole.Killer);
        }
        var rate = killerWins / (double)games;
        var line = $"{players} people: Killer wins {rate:P1}, avg days {days / (double)games:F1}, clues {clues}, events {events}, reveals {reveals}, innocents hanged {wrongHangs} | "
                   + string.Join(", ", byHost.Select(kv => $"{kv.Key} {kv.Value.Killer * 100 / Math.Max(1, kv.Value.Games)}%"));
        line += " | killer dies on day: " + string.Join(" ", killerDeath.Select((n, d) => $"{d}:{n}").Skip(1).Take(8)) + " | " + string.Join(", ", causes.Select(kv => kv.Key + " " + kv.Value));
        output.WriteLine(line);
        Console.WriteLine("SIM " + line);
        Assert.InRange(rate, 0.30, 0.60);
    }

    [Theory]
    [InlineData(VillageRole.Killer)]
    [InlineData(VillageRole.Confessor)]
    [InlineData(VillageRole.Healer)]
    [InlineData(VillageRole.Hunter)]
    [InlineData(VillageRole.Villager)]
    [InlineData(VillageRole.Watchman)]
    [InlineData(VillageRole.Beggar)]
    [InlineData(VillageRole.Tracker)]
    [InlineData(VillageRole.Innkeeper)]
    [InlineData(VillageRole.Herbalist)]
    [InlineData(VillageRole.Blacksmith)]
    [InlineData(VillageRole.Bellringer)]
    [InlineData(VillageRole.Matchmaker)]
    [InlineData(VillageRole.Judge)]
    [InlineData(VillageRole.Monk)]
    [InlineData(VillageRole.Mayor)]
    public void A_scripted_human_can_play_every_role_to_the_end(VillageRole role)
    {
        foreach (var host in Enum.GetValues<HostKind>())
            for (var s = 0; s < 4; s++)
            {
                var m = Fixtures.WithHumanRole(role, 20, seed: s * 101 + (int)host * 7 + 1, host: host);
                Fixtures.PlayHuman(m);
                Assert.Equal(VillagePhase.Finished, m.Phase);
            }
    }
}
