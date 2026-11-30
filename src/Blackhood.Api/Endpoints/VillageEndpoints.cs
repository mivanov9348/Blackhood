using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Serialization;
using Blackhood.Api.Characters;
using Blackhood.Api.GameLogs;
using Blackhood.Data;
using Blackhood.Engine.Village;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Blackhood.Api.Endpoints;

public sealed record NewVillage(int? Players);

/// <summary>
/// One move of the human. Type: night (Target/Target2; null target = leave an optional skill unused),
/// confess (Target), continue, speak (Statement + Target/Target2/Role), vote (Target, −1 = abstain),
/// pardon (the Judge), shoot (Target), watch.
/// </summary>
public sealed record VillageAction(string Type, int? Target = null, StatementKind? Statement = null, VillageRole? Role = null, int? Target2 = null)
{
    public override string ToString() =>
        Type + (Statement is { } s ? $" {s}" : "") + (Target is { } t ? $" → {t}" : "") + (Target2 is { } t2 ? $" & {t2}" : "") + (Role is { } r ? $" as {r}" : "");
}

public sealed record VillageSummary(Guid Id, string VillageName, int Players, int Day, string Phase, string Role, string? Winner, bool? Won, DateTime StartedAt);

public static class VillageEndpoints
{
    private static readonly JsonSerializerOptions StateJson = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    public static void MapVillageEndpoints(this IEndpointRouteBuilder app)
    {
        var village = app.MapGroup("/api/village").RequireAuthorization();

        // Enter a village: pick the size, villagers are drawn from the published characters.
        village.MapPost("/matches", async (NewVillage request, ClaimsPrincipal principal, UserManager<AppUser> users, BlackhoodDbContext db, TableCatalog catalog) =>
        {
            var user = await users.GetUserAsync(principal);
            if (user is null) return Results.Unauthorized();
            var size = request.Players ?? 12;
            if (size is < VillageRules.MinPlayers or > VillageRules.MaxPlayers)
                return Results.BadRequest(new { message = $"A village has {VillageRules.MinPlayers}–{VillageRules.MaxPlayers} people." });

            // Written characters first; generated townsfolk fill the rest.
            var pool = await catalog.GetGuestPoolAsync();

            var seed = Random.Shared.Next();
            var match = VillageGame.Create(user.UserName ?? "You", seed, pool, size);
            db.Matches.Add(new MatchRecord
            {
                Id = match.Id,
                UserId = user.Id,
                Mode = MatchMode.Singleplayer,
                Game = GameKinds.Village,
                Seed = seed,
                StateJson = JsonSerializer.Serialize(match, StateJson),
            });

            var log = await GameLogWriter.ForAsync(db, match.Id, user.Id, GameKinds.Village);
            VillageLog.Start(log, match);
            VillageLog.Delta(log, match, 0, 0);
            Settle(match, db.Matches.Local.First(r => r.Id == match.Id), log);

            await db.SaveChangesAsync();
            return Results.Ok(VillageView.ForSeat(match, 0));
        });

        // The menu's list of recent villages.
        village.MapGet("/matches", async (ClaimsPrincipal principal, UserManager<AppUser> users, BlackhoodDbContext db) =>
        {
            var user = await users.GetUserAsync(principal);
            if (user is null) return Results.Unauthorized();
            var records = await db.Matches.AsNoTracking()
                .Where(r => r.UserId == user.Id && r.Game == GameKinds.Village)
                .OrderByDescending(r => r.StartedAt).Take(8).ToListAsync();

            var list = new List<VillageSummary>();
            foreach (var r in records)
            {
                var m = Deserialize(r.StateJson);
                if (m is null) continue;
                var me = m.Players[0];
                list.Add(new VillageSummary(m.Id, m.VillageName, m.Players.Count, m.Day, m.Phase.ToString(), me.Role.ToString(),
                    m.Winner?.ToString(), m.Winner is { } w ? w == me.Team : null, r.StartedAt));
            }
            return Results.Ok(list);
        });

        village.MapGet("/matches/{id:guid}", async (Guid id, ClaimsPrincipal principal, UserManager<AppUser> users, BlackhoodDbContext db) =>
        {
            var (_, _, match) = await LoadAsync(id, principal, users, db);
            return match is null ? Results.NotFound() : Results.Ok(VillageView.ForSeat(match, 0));
        });

        // The arrival scene was watched (or skipped).
        village.MapPost("/matches/{id:guid}/intro-complete", async (Guid id, ClaimsPrincipal principal, UserManager<AppUser> users, BlackhoodDbContext db) =>
        {
            var (_, record, match) = await LoadAsync(id, principal, users, db);
            if (match is null) return Results.NotFound();
            match.IntroDone = true;
            record!.StateJson = JsonSerializer.Serialize(match, StateJson);
            await db.SaveChangesAsync();
            return Results.Ok(VillageView.ForSeat(match, 0));
        });

        village.MapPost("/matches/{id:guid}/act", async (Guid id, VillageAction action, ClaimsPrincipal principal, UserManager<AppUser> users, BlackhoodDbContext db) =>
        {
            var (user, record, match) = await LoadAsync(id, principal, users, db);
            if (match is null) return Results.NotFound();
            if (match.Phase == VillagePhase.Finished) return Results.BadRequest(new { message = "The story of this village is over." });

            var log = await GameLogWriter.ForAsync(db, match.Id, user!.Id, GameKinds.Village);
            var (eventsBefore, notesBefore, dayBefore, phaseBefore) = (match.Events.Count, match.Notes.Count, match.Day, match.Phase);
            try
            {
                switch (action.Type)
                {
                    case "night": VillageGame.NightAct(match, 0, action.Target, action.Target2); break;
                    case "confess": VillageGame.Confess(match, 0, action.Target ?? -1); break;
                    case "pardon": VillageGame.Pardon(match, 0); break;
                    case "continue": VillageGame.Continue(match, 0); break;
                    case "speak": VillageGame.Speak(match, 0, action.Statement ?? StatementKind.Silent, action.Target, action.Role, action.Target2); break;
                    case "vote": VillageGame.CastVote(match, 0, action.Target ?? -1); break;
                    case "shoot": VillageGame.HunterShoot(match, 0, action.Target ?? -1); break;
                    case "watch": VillageGame.WatchToEnd(match, 0); break;
                    default: throw new VillageRuleException($"Unknown action '{action.Type}'.");
                }
            }
            catch (VillageRuleException ex)
            {
                VillageLog.Error(log, match, action, ex.Message);
                await db.SaveChangesAsync();
                return Results.BadRequest(new { message = ex.Message });
            }

            VillageLog.Action(log, dayBefore, phaseBefore, action);
            VillageLog.Delta(log, match, eventsBefore, notesBefore);
            Settle(match, record!, log);

            record.StateJson = JsonSerializer.Serialize(match, StateJson);
            await db.SaveChangesAsync();
            return Results.Ok(VillageView.ForSeat(match, 0));
        });
    }

    private static void Settle(VillageMatch match, MatchRecord record, GameLogWriter log)
    {
        if (match.Phase != VillagePhase.Finished || record.Settled) return;
        record.Settled = true;
        record.FinishedAt = DateTime.UtcNow;
        VillageLog.Result(log, match);
    }

    private static VillageMatch? Deserialize(string json)
    {
        try { return JsonSerializer.Deserialize<VillageMatch>(json, StateJson); }
        catch (JsonException) { return null; }
    }

    private static async Task<(AppUser? User, MatchRecord? Record, VillageMatch? Match)> LoadAsync(
        Guid id, ClaimsPrincipal principal, UserManager<AppUser> users, BlackhoodDbContext db)
    {
        var user = await users.GetUserAsync(principal);
        if (user is null) return (null, null, null);
        var record = await db.Matches.FirstOrDefaultAsync(m => m.Id == id && m.UserId == user.Id && m.Game == GameKinds.Village);
        return record is null ? (user, null, null) : (user, record, Deserialize(record.StateJson));
    }
}
