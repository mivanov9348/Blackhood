using System.Text.Json;
using Blackhood.Engine.Village;

namespace Blackhood.Engine.Tests;

public class VillageRulesTests
{
    [Theory]
    [InlineData(8)]
    [InlineData(12)]
    [InlineData(16)]
    [InlineData(20)]
    public void Every_deck_has_one_killer_and_the_core_roles(int players)
    {
        for (var s = 0; s < 50; s++)
        {
            var deck = VillageRules.Deck(players, new Rng(s));
            Assert.Equal(players, deck.Count);
            Assert.Equal(1, deck.Count(r => r == VillageRole.Killer));
            Assert.Contains(VillageRole.Confessor, deck);
            Assert.Contains(VillageRole.Healer, deck);
            Assert.Contains(VillageRole.Hunter, deck);
            Assert.True(deck.Count(r => r == VillageRole.Twin) is 0 or 2);
            foreach (var r in deck.Where(VillageRules.Unique)) Assert.Equal(1, deck.Count(x => x == r));
        }
    }

    [Fact]
    public void Villages_bigger_than_the_cast_are_filled_with_townsfolk()
    {
        var m = VillageGame.Create("You", 3, Fixtures.Guests(5), 20);
        Assert.Equal(20, m.Players.Count);
        Assert.Equal(20, m.Players.Select(p => p.Name).Distinct().Count());
        Assert.Contains(m.Players, p => p.Guest?.Code.StartsWith('T') == true);
    }

    [Fact]
    public void Nobody_sees_other_roles_not_even_of_the_dead()
    {
        var m = Fixtures.WithHumanRole(VillageRole.Villager);
        var view = VillageView.ForSeat(m, 0);
        Assert.Equal(VillageRole.Villager, view.Players[0].Role);
        Assert.All(view.Players.Where(p => !p.IsMe), p => Assert.Null(p.Role));
        Assert.DoesNotContain(m.Events, e => e.Kind == "death" && e.Text.Contains("They were"));
    }

    [Fact]
    public void The_killer_kills_at_night_and_the_village_wakes_to_a_body()
    {
        var m = Fixtures.WithHumanRole(VillageRole.Killer, host: HostKind.Reeve);
        var p = VillageView.ForSeat(m, 0).Pending!;
        Assert.Equal("kill", p.Kind);
        var victim = m.Players.First(o => o.Role == VillageRole.Villager).Seat;
        VillageGame.NightAct(m, 0, victim);
        Assert.NotEqual(VillagePhase.Night, m.Phase);
        Assert.True(!m.Players[victim].Alive || m.LastDawn!.Survived.Contains(victim) || m.Manner == KillerManner.Poisoner);
    }

    [Fact]
    public void The_confessor_learns_an_exact_role_every_day()
    {
        var m = Fixtures.WithHumanRole(VillageRole.Confessor);
        if (m.Phase != VillagePhase.Dawn) return;
        var p = VillageView.ForSeat(m, 0).Pending!;
        Assert.Equal("confess", p.Kind);
        Assert.Throws<VillageRuleException>(() => VillageGame.Continue(m, 0));

        var target = m.Players.First(o => o.Alive && !o.IsHuman && o.Role != VillageRole.Killer);
        VillageGame.Confess(m, 0, target.Seat);
        Assert.Equal(target.Role, m.Players[0].Known[target.Seat]);
        Assert.Equal(target.Role, VillageView.ForSeat(m, 0).Players[target.Seat].KnownRole);
        Assert.Equal("continue", VillageView.ForSeat(m, 0).Pending!.Kind);
    }

    [Fact]
    public void The_strangler_fools_the_confessor_once()
    {
        for (var s = 1; s < 3000; s++)
        {
            var m = VillageGame.Create("You", s, Fixtures.Guests(), 12, HostKind.Reeve);
            if (m.Players[0].Role != VillageRole.Confessor || m.Manner != KillerManner.Strangler || m.Phase != VillagePhase.Dawn || !m.Killer!.Alive || !m.Players[0].Alive || m.Event == TownEvent.Fog) continue;
            VillageGame.Confess(m, 0, m.Killer.Seat);
            Assert.Equal(VillageRole.Villager, m.Players[0].Known[m.Killer.Seat]);
            return;
        }
        Assert.Fail("No suitable seed.");
    }

    [Fact]
    public void The_healer_saves_and_cannot_heal_the_same_person_twice()
    {
        var m = Fixtures.WithHumanRole(VillageRole.Healer);
        m.Night[m.Killer!.Seat] = new NightChoice(0);
        VillageGame.NightAct(m, 0, 0);
        if (m.Manner != KillerManner.Butcher)
        {
            Assert.True(m.Players[0].Alive);
            Assert.Contains(0, m.LastDawn!.Survived);
        }
        Assert.Equal(0, m.Players[0].LastHealed);
    }

    [Fact]
    public void The_watchman_dies_in_place_of_the_guarded_and_wounds_the_killer()
    {
        var m = Fixtures.WithHumanRole(VillageRole.Watchman, players: 20);
        var guarded = m.Players.First(o => o.Role == VillageRole.Villager && o.Alive);
        m.Night[m.Killer!.Seat] = new NightChoice(guarded.Seat);
        if (Fixtures.NpcOrNull(m, VillageRole.Innkeeper) is { } inn) m.Night[inn.Seat] = new NightChoice(guarded.Seat);
        if (Fixtures.NpcOrNull(m, VillageRole.Bellringer) is { } bell) bell.AbilityUsed = true;
        VillageGame.NightAct(m, 0, guarded.Seat);
        Assert.False(m.Players[0].Alive);
        Assert.True(guarded.Alive);
        Assert.True(m.KillerWounded || m.Phase == VillagePhase.Finished || m.Day > 1);
    }

    [Fact]
    public void A_dead_human_can_skip_to_the_end()
    {
        var m = Fixtures.WithHumanRole(VillageRole.Villager);
        Fixtures.PlayHuman(m);
        Assert.Equal(VillagePhase.Finished, m.Phase);
        Assert.NotNull(m.Winner);
        Assert.All(VillageView.ForSeat(m, 0).Players, p => Assert.NotNull(p.Role));
    }

    [Fact]
    public void Hanging_the_killer_ends_the_game()
    {
        var m = Fixtures.WithHumanRole(VillageRole.Villager, players: 8);
        while (m.Phase is VillagePhase.Dawn or VillagePhase.HunterShot) VillageGame.Continue(m, 0);
        while (m.Phase == VillagePhase.Discussion) VillageGame.Speak(m, 0, StatementKind.Silent);
        if (m.Phase != VillagePhase.Vote || !m.Killer!.Alive || m.Event is TownEvent.Feast) return;
        foreach (var p in m.Living.Where(p => !p.IsHuman)) m.Votes[p.Seat] = m.Killer.Seat;
        VillageGame.CastVote(m, 0, m.Killer.Seat);
        Assert.Equal(VillagePhase.Finished, m.Phase);
        Assert.Equal(Team.Village, m.Winner);
    }

    [Fact]
    public void The_witchfinder_forbids_abstaining()
    {
        var m = Fixtures.WithHumanRole(VillageRole.Villager, host: HostKind.Witchfinder);
        while (m.Phase is VillagePhase.Dawn) VillageGame.Continue(m, 0);
        while (m.Phase == VillagePhase.Discussion) VillageGame.Speak(m, 0, StatementKind.Silent);
        if (m.Phase != VillagePhase.Vote || m.SickSeat == 0) return;
        Assert.Throws<VillageRuleException>(() => VillageGame.CastVote(m, 0, -1));
    }

    [Fact]
    public void Clues_describe_the_real_killer()
    {
        var m = VillageGame.Create(null, 11, Fixtures.Guests(), 16, HostKind.Gravedigger);
        Assert.Equal(VillagePhase.Finished, m.Phase);
        foreach (var e in m.Events.Where(e => e.Kind == "clue"))
            Assert.Contains(m.CluesGiven, f => e.Text.Contains(Looks.Clue(f, m.Killer!.Look)));
    }

    [Fact]
    public void A_match_survives_a_json_round_trip()
    {
        var m = Fixtures.WithHumanRole(VillageRole.Healer);
        var back = JsonSerializer.Deserialize<VillageMatch>(JsonSerializer.Serialize(m))!;
        Assert.Equal(m.Players.Select(p => p.Role), back.Players.Select(p => p.Role));
        Assert.Equal(m.Players.Select(p => p.Look), back.Players.Select(p => p.Look));
        Fixtures.PlayHuman(back);
        Assert.Equal(VillagePhase.Finished, back.Phase);
    }
}
