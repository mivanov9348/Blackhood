namespace Blackhood.Engine.Village;

/// <summary>What one seat sees. Roles stay hidden — even of the dead — until the end.</summary>
public sealed record VillageView(
    Guid Id,
    string VillageName,
    int Day,
    int MaxDays,
    VillagePhase Phase,
    bool IntroDone,
    HostView Host,
    VillageSelf Me,
    IReadOnlyList<VillagerView> Players,
    PendingAction? Pending,
    IReadOnlyList<Statement> Today,
    IReadOnlyList<VillageEvent> Events,
    IReadOnlyList<VillageNote> Notes,
    DawnReport? Dawn,
    VerdictReport? Verdict,
    TownEvent TodayEvent,
    string? TodayEventText,
    IReadOnlyList<string> Clues,
    bool MayorRevealed,
    bool PowersLost,
    int? SickSeat,
    Team? Winner,
    string? KillerManner,
    int Total)
{
    public static VillageView ForSeat(VillageMatch m, int seat)
    {
        var me = m.Players[seat];
        var finished = m.Phase == VillagePhase.Finished;
        var host = HostInfo.Of(m.Host);

        var players = m.Players.Select(p => new VillagerView(
            p.Seat, p.Guest?.Code ?? "", p.Name, p.Guest?.Title ?? "Newcomer", p.Guest?.PortraitHue ?? 30, p.Guest?.HasPortrait ?? false,
            p.Seat == seat, p.Alive, p.DeathCause,
            finished || p.Seat == seat ? p.Role : null,
            me.Known.TryGetValue(p.Seat, out var k) ? k : null,
            p.ClaimedRole,
            m.Phase == VillagePhase.Vote && m.Votes.ContainsKey(p.Seat),
            p.Look.ToString(),
            p.Seat == seat ? p.BoundTo : me.BoundTo == p.Seat ? seat : null,
            p.Guest is { } g ? new VillagerIntro(g.FirstLine, g.FirstLineDirection, g.IntroGesture) : null)).ToList();

        return new VillageView(
            m.Id, m.VillageName, m.Day, m.MaxDays, m.Phase, m.IntroDone,
            new HostView(host.Name, host.Title, host.Hue, host.Style, host.Say(host.Greeting, m), host.Say(host.RoleNote, m)),
            new VillageSelf(seat, me.Name, me.Role, me.Alive, me.LastHealed, VillageRules.Description(me.Role), me.AbilityUsed,
                me.Role == VillageRole.Killer ? $"You kill as {VillageRules.MannerName(m.Manner)}. {VillageRules.MannerDescription(m.Manner)}" : null),
            players,
            PendingFor(m, me),
            m.Today.ToList(),
            m.Events,
            m.Notes.Where(n => n.Seat == seat).ToList(),
            m.LastDawn,
            m.LastVerdict,
            m.Event,
            m.Event == TownEvent.None ? null : $"{VillageRules.EventName(m.Event)}. {VillageRules.EventText(m.Event)}",
            m.CluesGiven.Select(f => Looks.Clue(f, m.Killer!.Look)).ToList(),
            m.MayorRevealed,
            m.PowersLost,
            m.SickSeat,
            m.Winner,
            finished ? VillageRules.MannerName(m.Manner) : null,
            m.Players.Count);
    }

    private static PendingAction? PendingFor(VillageMatch m, Villager me)
    {
        var others = m.Living.Where(p => p != me).Select(p => p.Seat).ToList();
        switch (m.Phase)
        {
            case VillagePhase.Night:
                return VillageGame.NightPending(m, me);
            case VillagePhase.Dawn when VillageGame.ConfessPending(m, me):
                return new PendingAction("confess", others.Where(s => !me.Known.ContainsKey(s)).ToList());
            case VillagePhase.Dawn:
            case VillagePhase.Verdict:
                return new PendingAction("continue", []);
            case VillagePhase.HunterShot when m.PendingHunter == me.Seat:
                return new PendingAction("shoot", others);
            case VillagePhase.Discussion when me.Alive && m.SpeakIndex < m.SpeakOrder.Count && m.SpeakOrder[m.SpeakIndex] == me.Seat:
                return new PendingAction("speak", others);
            case VillagePhase.Vote when me.Alive && me.Seat != m.SickSeat && !m.Votes.ContainsKey(me.Seat):
                return new PendingAction("vote", others, Optional: m.Host != HostKind.Witchfinder,
                    CanPardon: me.Role == VillageRole.Judge && !me.AbilityUsed && !m.PowersLost && !m.JudgeCancel);
            default:
                return null;
        }
    }
}

public sealed record HostView(string Name, string Title, int Hue, string Style, string Greeting, string RoleNote);

public sealed record VillageSelf(int Seat, string Name, VillageRole Role, bool Alive, int? LastHealed, string Description, bool AbilityUsed, string? Manner);

public sealed record VillagerView(
    int Seat, string Code, string Name, string Title, int PortraitHue, bool HasPortrait,
    bool IsMe, bool Alive, DeathCause? DeathCause,
    /// <summary>Only your own role — and everyone's at the end.</summary>
    VillageRole? Role,
    /// <summary>What you know for certain about them (Confessor, Gravedigger, Twin).</summary>
    VillageRole? KnownRole,
    VillageRole? ClaimedRole,
    bool HasVoted,
    string Look,
    /// <summary>The seat you are bound to by the Matchmaker (shown on both of you).</summary>
    int? BoundTo,
    VillagerIntro? Intro);

public sealed record VillagerIntro(string Line, string? Direction, string Gesture);
