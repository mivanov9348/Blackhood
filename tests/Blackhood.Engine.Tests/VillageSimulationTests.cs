using Blackhood.Engine.Village;
using Xunit.Abstractions;

namespace Blackhood.Engine.Tests;

/// <summary>Whole villages of NPCs playing against each other — balance and stability.</summary>
public class VillageSimulationTests(ITestOutputHelper output)
{
    [Theory]
    [InlineData(7)]
    [InlineData(9)]
    [InlineData(11)]
    public void Npc_villages_finish_with_a_fair_balance(int players)
    {
        const int games = 400;
        int hoodedWins = 0, days = 0, saves = 0, shots = 0, claims = 0, hangs = 0, hoodHangs = 0, day1Hood = 0, shotHoods = 0, tells = 0;
        for (var s = 0; s < games; s++)
        {
            var m = VillageGame.Create(null, 1000 + s, Fixtures.Guests(), players);
            Assert.Equal(VillagePhase.Finished, m.Phase);
            if (m.Winner == Team.Hooded) hoodedWins++;
            days += m.Day;
            saves += m.Events.Count(e => e.Kind == "dawn" && e.Text.Contains("splintered"));
            shots += m.Events.Count(e => e.Kind == "shot");
            claims += m.Statements.Count(st => st.Kind == StatementKind.Investigation);
            hangs += m.Players.Count(p => p.DeathCause == DeathCause.Hanged);
            hoodHangs += m.Players.Count(p => p.DeathCause == DeathCause.Hanged && p.Role == VillageRole.Hooded);
            day1Hood += m.Players.Count(p => p.DeathCause == DeathCause.Hanged && p.Role == VillageRole.Hooded && p.DiedDay == 1);
            shotHoods += m.Players.Count(p => p.DeathCause == DeathCause.Shot && p.Role == VillageRole.Hooded);
            tells += m.Events.Count(e => e.Kind == "tell");
        }
        var rate = hoodedWins / (double)games;
        var line = $"{players} players: Hooded win {rate:P1}, avg days {days / (double)games:F1}, saves {saves}, hunter shots {shots} ({shotHoods} on Hooded), " +
                   $"inquisitor claims {claims}, hanged {hangs} ({hoodHangs} Hooded, {day1Hood} on day 1), tells {tells}";
        output.WriteLine(line);
        Console.WriteLine("SIM " + line);
        Assert.InRange(rate, 0.25, 0.75);
    }

    [Theory]
    [InlineData(VillageRole.Villager)]
    [InlineData(VillageRole.Hooded)]
    [InlineData(VillageRole.Healer)]
    [InlineData(VillageRole.Inquisitor)]
    [InlineData(VillageRole.Hunter)]
    public void A_scripted_human_can_play_every_role_to_the_end(VillageRole role)
    {
        foreach (var size in VillageRules.Sizes)
        {
            if (role == VillageRole.Hunter && size < 9) continue;
            for (var s = 0; s < 20; s++)
            {
                var m = Fixtures.WithHumanRole(role, size, seed: s * 37 + 1);
                Fixtures.PlayHuman(m);
                Assert.Equal(VillagePhase.Finished, m.Phase);
            }
        }
    }
}
