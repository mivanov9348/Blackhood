using Blackhood.Engine.Village;

namespace Blackhood.Api.GameLogs;

/// <summary>What gets written to GameLogs for a village. Logs see everything — roles included.</summary>
public static class VillageLog
{
    public static void Start(GameLogWriter log, VillageMatch m) =>
        log.Add(m.Day, m.Phase.ToString(), "start",
            $"{m.VillageName}, {m.Players.Count} souls, host {m.Host}, killer manner {m.Manner}, seed {m.Seed}. " + string.Join(", ", m.Players.Select(p => $"{p.Seat} {p.Name} = {p.Role}")),
            new { m.Seed, m.VillageName, m.Host, m.Manner, Players = m.Players.Select(p => new { p.Seat, p.Name, Code = p.Guest?.Code, p.IsHuman, p.Role, p.Traits, Look = p.Look.ToString() }) });

    public static void Action(GameLogWriter log, int day, VillagePhase phase, object action) =>
        log.Add(day, phase.ToString(), "action", action.ToString() ?? "", action);

    public static void Error(GameLogWriter log, VillageMatch m, object action, string message) =>
        log.Add(m.Day, m.Phase.ToString(), "error", message, action);

    public static void Delta(GameLogWriter log, VillageMatch m, int eventsBefore, int notesBefore)
    {
        var events = m.Events.Skip(eventsBefore).ToList();
        if (events.Count > 0)
            log.Add(m.Day, m.Phase.ToString(), "events", string.Join("\n", events.Select(e => $"[d{e.Day} {e.Kind}] {e.Text}")));

        // Night secrets nobody at the table sees: who aimed at whom, and every private note.
        var notes = m.Notes.Skip(notesBefore).ToList();
        if (notes.Count > 0)
            log.Add(m.Day, m.Phase.ToString(), "notes", string.Join("\n", notes.Select(n => $"[d{n.Day} → {m.Players[n.Seat].Name}] {n.Text}")));
    }

    public static void Result(GameLogWriter log, VillageMatch m)
    {
        var human = m.Human;
        var won = human is not null && human.Team == m.Winner;
        log.Add(m.Day, m.Phase.ToString(), "result",
            $"{m.Winner} win on day {m.Day} · human was {human?.Role} ({(human?.Alive == true ? "alive" : "dead")}) and {(won ? "won" : "lost")}",
            new { m.Winner, m.Day, HumanRole = human?.Role, HumanAlive = human?.Alive, Won = won });
    }
}
