namespace Blackhood.Engine.Village;

/// <summary>What one seat sees. Other roles stay hidden until death or the end.</summary>
public sealed record VillageView(
    Guid Id,
    string VillageName,
    int Day,
    VillagePhase Phase,
    bool IntroDone,
    VillageSelf Me,
    IReadOnlyList<VillagerView> Players,
    PendingAction? Pending,
    IReadOnlyList<Statement> Today,
    IReadOnlyList<VillageEvent> Events,
    IReadOnlyList<VillageNote> Notes,
    DawnReport? Dawn,
    VerdictReport? Verdict,
    Team? Winner,
    int HoodedLeft,
    int Total)
{
    public static VillageView ForSeat(VillageMatch m, int seat)
    {
        var me = m.Players[seat];
        var finished = m.Phase == VillagePhase.Finished;

        var players = m.Players.Select(p => new VillagerView(
            p.Seat, p.Guest?.Code ?? "", p.Name, p.Guest?.Title ?? "Newcomer", p.Guest?.PortraitHue ?? 30, p.Guest?.HasPortrait ?? false,
            p.Seat == seat, p.Alive, p.DeathCause,
            finished || !p.Alive || p.Seat == seat || (me.Role == VillageRole.Hooded && p.Role == VillageRole.Hooded) ? p.Role : null,
            p.ClaimedRole,
            me.Checked.TryGetValue(p.Seat, out var c) && me.Role == VillageRole.Inquisitor ? c : null,
            m.Phase == VillagePhase.Vote && m.Votes.ContainsKey(p.Seat),
            p.Guest is { } g ? new VillagerIntro(g.FirstLine, g.FirstLineDirection, g.IntroGesture) : null)).ToList();

        return new VillageView(
            m.Id, m.VillageName, m.Day, m.Phase, m.IntroDone,
            new VillageSelf(seat, me.Name, me.Role, me.Alive, me.LastHealed),
            players,
            PendingFor(m, me),
            m.Today.ToList(),
            m.Events,
            m.Notes.Where(n => n.Seat == seat).ToList(),
            m.LastDawn,
            m.LastVerdict,
            m.Winner,
            finished ? 0 : m.Living.Count(p => p.Role == VillageRole.Hooded),
            m.Players.Count);
    }

    private static PendingAction? PendingFor(VillageMatch m, Villager me)
    {
        var others = m.Living.Where(p => p != me).Select(p => p.Seat).ToList();
        switch (m.Phase)
        {
            case VillagePhase.Night when me.Alive && !m.HumanNightDone:
                return me.Role switch
                {
                    VillageRole.Hooded => new PendingAction("kill", m.Living.Where(p => p.Role != VillageRole.Hooded).Select(p => p.Seat).ToList()),
                    VillageRole.Healer => new PendingAction("heal", m.Living.Where(p => p.Seat != me.LastHealed).Select(p => p.Seat).ToList()),
                    VillageRole.Inquisitor => new PendingAction("investigate", others),
                    _ => null,
                };
            case VillagePhase.Dawn:
            case VillagePhase.Verdict:
                return new PendingAction("continue", []);
            case VillagePhase.HunterShot when m.PendingHunter == me.Seat:
                return new PendingAction("shoot", others);
            case VillagePhase.Discussion when me.Alive && m.SpeakIndex < m.SpeakOrder.Count && m.SpeakOrder[m.SpeakIndex] == me.Seat:
                return new PendingAction("speak", others);
            case VillagePhase.Vote when me.Alive && !m.Votes.ContainsKey(me.Seat):
                return new PendingAction("vote", others);
            default:
                return null;
        }
    }
}

public sealed record VillageSelf(int Seat, string Name, VillageRole Role, bool Alive, int? LastHealed);

public sealed record VillagerView(
    int Seat, string Code, string Name, string Title, int PortraitHue, bool HasPortrait,
    bool IsMe, bool Alive, DeathCause? DeathCause, VillageRole? Role, VillageRole? ClaimedRole,
    bool? CheckedHooded, bool HasVoted, VillagerIntro? Intro);

public sealed record VillagerIntro(string Line, string? Direction, string Gesture);

/// <summary>What the human must do now: kill / heal / investigate / speak / vote / shoot / continue.</summary>
public sealed record PendingAction(string Kind, IReadOnlyList<int> Targets);
