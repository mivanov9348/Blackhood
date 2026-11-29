using Blackhood.Data;
using Blackhood.Data.Characters;
using Blackhood.Engine;
using Microsoft.EntityFrameworkCore;
using EngineTell = Blackhood.Engine.Tell;
using EngineTellState = Blackhood.Engine.TellState;

namespace Blackhood.Api.Characters;

/// <summary>Turns published database characters into the engine's villager records.</summary>
public sealed class TableCatalog(BlackhoodDbContext db)
{
    public async Task<List<TableGuest>> GetGuestPoolAsync(CancellationToken ct = default)
    {
        var participants = await Query().Where(c => c.Kind == CharacterKind.Participant).ToListAsync(ct);
        return participants.Select(ToGuest).ToList();
    }

    public static TableGuest ToGuest(Character c)
    {
        var first = c.Lines.Where(l => l.Situation == LineSituation.FirstMeeting).OrderBy(l => l.Order).FirstOrDefault();
        var tells = c.Tells.OrderBy(t => t.Order)
            .Select(t => new EngineTell((EngineTellState)(int)t.State, t.Description, t.Fakeable))
            .ToList();
        var gesture = c.Tells.Where(t => t.VisibleWithoutDossier).OrderBy(t => t.Order).FirstOrDefault()?.Description ?? "";
        var s = c.Skills;
        var d = c.Drives;

        return new TableGuest(
            c.Code,
            c.Name,
            c.Title,
            c.Appearance.PortraitHue,
            HasPortrait(c),
            new Traits(s.Insight, s.Calculation, s.Cunning, s.Charisma, s.Composure,
                d.Greed, d.Boldness, d.Loyalty, d.Revenge, d.Patience, d.Ambition, d.Pride, d.FearOfLoss),
            tells,
            first?.Text ?? "…",
            first?.Direction,
            Line(c, LineSituation.HostIntroduction, c.Name + "."),
            Line(c, LineSituation.MetAgain, first?.Text ?? "…"),
            Line(c, LineSituation.Death, ""),
            gesture,
            Line(c, LineSituation.Accused, ""));
    }

    private IQueryable<Character> Query() => db.Characters
        .AsNoTracking()
        .AsSplitQuery()
        .Include(c => c.Lines)
        .Include(c => c.Tells)
        .Include(c => c.Assets)
        .Where(c => c.Status == ContentStatus.Published);

    public static bool HasPortrait(Character c) =>
        c.Assets.Any(a => a.Kind == AssetKind.Portrait && a.Expression == Expression.Neutral);

    private static string Line(Character c, LineSituation s, string fallback) =>
        c.Lines.Where(l => l.Situation == s).OrderBy(l => l.Order).FirstOrDefault()?.Text ?? fallback;
}
