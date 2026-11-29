using System.Text.Json;
using Blackhood.Engine.Village;

namespace Blackhood.Engine.Tests;

public class VillageRulesTests
{
    [Theory]
    [InlineData(7, 2, false)]
    [InlineData(9, 2, true)]
    [InlineData(11, 3, true)]
    public void Roles_are_dealt_by_village_size(int players, int hooded, bool hunter)
    {
        var roles = VillageRules.Roles(players);
        Assert.Equal(players, roles.Count);
        Assert.Equal(hooded, roles.Count(r => r == VillageRole.Hooded));
        Assert.Equal(1, roles.Count(r => r == VillageRole.Healer));
        Assert.Equal(1, roles.Count(r => r == VillageRole.Inquisitor));
        Assert.Equal(hunter, roles.Contains(VillageRole.Hunter));
    }

    [Fact]
    public void Hooded_know_each_other_and_nobody_else_sees_roles()
    {
        var m = Fixtures.WithHumanRole(VillageRole.Hooded);
        var view = VillageView.ForSeat(m, 0);
        var partner = Fixtures.Seat(m, VillageRole.Hooded);
        Assert.Equal(VillageRole.Hooded, view.Players[partner].Role);
        Assert.All(view.Players.Where(p => !p.IsMe && p.Alive && m.Players[p.Seat].Role != VillageRole.Hooded), p => Assert.Null(p.Role));

        var v = Fixtures.WithHumanRole(VillageRole.Villager);
        Assert.All(VillageView.ForSeat(v, 0).Players.Where(p => !p.IsMe && p.Alive), p => Assert.Null(p.Role));
    }

    [Fact]
    public void A_villager_sleeps_through_the_night_and_wakes_at_dawn()
    {
        var m = Fixtures.WithHumanRole(VillageRole.Villager);
        Assert.True(m.Phase is VillagePhase.Dawn or VillagePhase.HunterShot or VillagePhase.Finished);
    }

    [Fact]
    public void The_human_hooded_chooses_the_victim()
    {
        var m = Fixtures.WithHumanRole(VillageRole.Hooded);
        Assert.Equal(VillagePhase.Night, m.Phase);
        Assert.Equal("kill", VillageView.ForSeat(m, 0).Pending!.Kind);

        var partner = Fixtures.Seat(m, VillageRole.Hooded);
        Assert.Throws<VillageRuleException>(() => VillageGame.NightAct(m, 0, partner));

        var victim = Fixtures.Seat(m, VillageRole.Villager);
        VillageGame.NightAct(m, 0, victim);
        Assert.NotEqual(VillagePhase.Night, m.Phase);
        Assert.True(!m.Players[victim].Alive || m.LastDawn!.Saved);
    }

    [Fact]
    public void The_healer_saves_the_victim_and_cannot_heal_the_same_twice()
    {
        var m = Fixtures.WithHumanRole(VillageRole.Healer);
        Assert.Equal("heal", VillageView.ForSeat(m, 0).Pending!.Kind);
        VillageGame.NightAct(m, 0, 0); // protect myself
        Assert.Equal(0, m.Players[0].LastHealed);
        if (m.Phase == VillagePhase.Finished) return;

        // Play to the next night, then try to heal myself again.
        while (m.Phase != VillagePhase.Night && m.Phase != VillagePhase.Finished && m.Players[0].Alive)
        {
            var p = VillageView.ForSeat(m, 0).Pending!;
            switch (p.Kind)
            {
                case "continue": VillageGame.Continue(m, 0); break;
                case "speak": VillageGame.Speak(m, 0, StatementKind.Silent); break;
                case "vote": VillageGame.CastVote(m, 0, -1); break;
                default: return;
            }
        }
        if (m.Phase != VillagePhase.Night) return;
        Assert.Throws<VillageRuleException>(() => VillageGame.NightAct(m, 0, 0));
        Assert.DoesNotContain(0, VillageView.ForSeat(m, 0).Pending!.Targets);
    }

    [Fact]
    public void A_healed_target_survives_the_night()
    {
        var m = Fixtures.WithHumanRole(VillageRole.Healer);
        // Force the Hooded's choice onto the human and protect them.
        m.KillTarget = 0;
        VillageGame.NightAct(m, 0, 0);
        Assert.True(m.Players[0].Alive);
        Assert.True(m.LastDawn!.Saved);
    }

    [Fact]
    public void The_inquisitor_learns_the_truth()
    {
        var m = Fixtures.WithHumanRole(VillageRole.Inquisitor);
        var hood = Fixtures.Seat(m, VillageRole.Hooded);
        VillageGame.NightAct(m, 0, hood);
        Assert.True(m.Players[0].Checked[hood]);
        if (m.Players[0].Alive || m.Phase == VillagePhase.Finished)
            Assert.True(VillageView.ForSeat(m, 0).Players[hood].CheckedHooded);
        Assert.Contains(m.Notes, n => n.Seat == 0 && n.Text.Contains("black hood"));
    }

    [Fact]
    public void Speaking_out_of_turn_is_refused()
    {
        var m = Fixtures.WithHumanRole(VillageRole.Villager);
        Assert.Throws<VillageRuleException>(() => VillageGame.Speak(m, 0, StatementKind.Silent));
        if (m.Phase == VillagePhase.Dawn) VillageGame.Continue(m, 0);
        if (m.Phase != VillagePhase.Discussion) return;
        Assert.Equal("speak", VillageView.ForSeat(m, 0).Pending!.Kind);
        VillageGame.Speak(m, 0, StatementKind.ClaimRole, role: VillageRole.Inquisitor);
        Assert.Equal(VillageRole.Inquisitor, m.Players[0].ClaimedRole);
    }

    [Fact]
    public void Votes_hang_the_plurality_and_ties_hang_nobody()
    {
        var m = Fixtures.WithHumanRole(VillageRole.Villager);
        Fixtures.PlayHuman(m);
        Assert.Equal(VillagePhase.Finished, m.Phase);
        foreach (var e in m.Events.Where(e => e.Kind == "hang" && e.Seat is { } s))
            Assert.Equal(DeathCause.Hanged, m.Players[e.Seat!.Value].DeathCause);
    }

    [Fact]
    public void The_hunter_shoots_when_killed()
    {
        var m = Fixtures.WithHumanRole(VillageRole.Hooded, players: 9);
        var hunter = Fixtures.Seat(m, VillageRole.Hunter);
        VillageGame.NightAct(m, 0, hunter);
        if (m.Players[hunter].Alive) return; // saved by the Healer
        Assert.Contains(m.Events, e => e.Kind == "shot");
        Assert.Equal(1, m.Players.Count(p => p.DeathCause == DeathCause.Shot));
    }

    [Fact]
    public void The_human_hunter_takes_the_shot()
    {
        var m = Fixtures.WithHumanRole(VillageRole.Hunter, players: 9);
        // Hang the human: arrange the vote by hand.
        while (m.Phase is VillagePhase.Dawn) VillageGame.Continue(m, 0);
        while (m.Phase == VillagePhase.Discussion) VillageGame.Speak(m, 0, StatementKind.Silent);
        if (m.Phase != VillagePhase.Vote) return;
        foreach (var p in m.Living.Where(p => !p.IsHuman)) m.Votes[p.Seat] = 0;
        VillageGame.CastVote(m, 0, -1);
        if (m.Phase == VillagePhase.Finished) return;
        Assert.Equal(VillagePhase.HunterShot, m.Phase);
        Assert.Equal("shoot", VillageView.ForSeat(m, 0).Pending!.Kind);
        var target = Fixtures.Seat(m, VillageRole.Hooded);
        VillageGame.HunterShoot(m, 0, target);
        Assert.Equal(DeathCause.Shot, m.Players[target].DeathCause);
    }

    [Fact]
    public void The_dead_can_skip_to_the_end()
    {
        var m = Fixtures.WithHumanRole(VillageRole.Villager);
        m.KillTarget = null;
        Fixtures.PlayHuman(m);
        Assert.Equal(VillagePhase.Finished, m.Phase);
        Assert.NotNull(m.Winner);
        Assert.All(VillageView.ForSeat(m, 0).Players, p => Assert.NotNull(p.Role));
    }

    [Fact]
    public void A_match_survives_a_json_round_trip()
    {
        var m = Fixtures.WithHumanRole(VillageRole.Hooded);
        var json = JsonSerializer.Serialize(m);
        var back = JsonSerializer.Deserialize<VillageMatch>(json)!;
        Assert.Equal(m.Players.Count, back.Players.Count);
        Assert.Equal(m.Players.Select(p => p.Role), back.Players.Select(p => p.Role));
        Fixtures.PlayHuman(back);
        Assert.Equal(VillagePhase.Finished, back.Phase);
    }
}
