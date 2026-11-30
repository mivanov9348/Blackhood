namespace Blackhood.Engine.Village;

public sealed class VillageRuleException(string message) : Exception(message);

/// <summary>All the numbers of a village in one place.</summary>
public static class VillageRules
{
    public const int MinPlayers = 8;
    public const int MaxPlayers = 20;
    public static readonly int[] Sizes = [8, 12, 16, 20];

    public static readonly string[] VillageNames = ["Blackmoor", "Ashford Hollow", "Wolfsbane", "Grimsby Marsh", "Cinderfold", "Ravenscar", "Hollowmere", "Thornwick"];

    /// <summary>Roles that may be drawn on top of the ones every village has. Twins come as a pair.</summary>
    public static readonly VillageRole[] Pool =
    [
        VillageRole.Gravedigger, VillageRole.Innkeeper, VillageRole.Beggar, VillageRole.Knight,
        VillageRole.Tracker, VillageRole.Mayor, VillageRole.Watchman, VillageRole.Witness,
        VillageRole.Judge, VillageRole.Herbalist, VillageRole.Twin, VillageRole.Bellringer,
        VillageRole.Blacksmith, VillageRole.Apprentice, VillageRole.Matchmaker, VillageRole.Elder, VillageRole.Monk,
    ];

    /// <summary>
    /// The deck: the Killer, the Confessor, the Healer and the Hunter are always there,
    /// a few plain Villagers, and the rest drawn from <see cref="Pool"/>.
    /// </summary>
    public static List<VillageRole> Deck(int players, Rng rng)
    {
        var deck = new List<VillageRole> { VillageRole.Killer, VillageRole.Confessor, VillageRole.Healer, VillageRole.Hunter };
        var villagers = players >= 20 ? 3 : 4;
        var pool = Pool.ToList();
        rng.Shuffle(pool);
        foreach (var r in pool)
        {
            var free = players - villagers - deck.Count;
            if (free <= 0) break;
            if (r == VillageRole.Twin)
            {
                if (free < 2) continue;
                deck.Add(VillageRole.Twin);
            }
            deck.Add(r);
        }
        while (deck.Count < players) deck.Add(VillageRole.Villager);
        return deck;
    }

    /// <summary>On the morning after this day the pass opens and the Killer escapes.</summary>
    public static int MaxDaysFor(int players) => Math.Min(5, 1 + players / 4);

    public static bool Unique(VillageRole r) => r is not (VillageRole.Villager or VillageRole.Twin);

    public static string Name(VillageRole r) => r switch
    {
        VillageRole.Villager => "Villager",
        _ => r.ToString(),
    };

    /// <summary>"the Healer", "a Villager", "the Killer"…</summary>
    public static string As(VillageRole r) => r switch
    {
        VillageRole.Villager => "a Villager",
        VillageRole.Twin => "a Twin",
        _ => "the " + r,
    };

    public static string Description(VillageRole r) => r switch
    {
        VillageRole.Killer => "Every night you kill one person. Nobody else knows who you are. Lie, accuse, survive.",
        VillageRole.Confessor => "Every day you may learn the exact role of one living person — only for yourself.",
        VillageRole.Healer => "Every night you protect one person from death — never the same person two nights in a row.",
        VillageRole.Hunter => "If you die, you shoot one person and take them with you.",
        VillageRole.Gravedigger => "You learn the true role of everyone who dies.",
        VillageRole.Watchman => "Every night you guard someone with your body. If the Killer comes, you die instead — and wound the Killer.",
        VillageRole.Beggar => "Every night you sit outside someone's house and see who goes in.",
        VillageRole.Tracker => "Every night you follow someone and see where they go.",
        VillageRole.Innkeeper => "Every night you get someone drunk: whatever they meant to do tonight fails.",
        VillageRole.Witness => "On the first night you saw a figure in the snow. One of three names is the Killer.",
        VillageRole.Herbalist => "Every night you learn who is attacked. Once a game, your potion can save them.",
        VillageRole.Knight => "Your armour will save you from the first attack.",
        VillageRole.Blacksmith => "Once a game you may forge a shield that saves someone from one death.",
        VillageRole.Mayor => "Claim your office in the square and your vote counts double from then on.",
        VillageRole.Judge => "Once a game you may cancel the day's hanging.",
        VillageRole.Bellringer => "Once a game you may ring the bell at midnight: nothing happens that night.",
        VillageRole.Apprentice => "When the Confessor or the Healer dies, you take over their role.",
        VillageRole.Twin => "You and your twin know each other. Neither of you is the Killer.",
        VillageRole.Matchmaker => "On the first night you bind two people: if one dies, the other dies of grief.",
        VillageRole.Elder => "You survive one attack. But if the village hangs you, every gift in the village is lost.",
        VillageRole.Monk => "You have taken a vow of silence. You cannot speak in the square — only vote.",
        _ => "You have no gift — only your eyes, your voice and your vote.",
    };

    public static string MannerName(KillerManner k) => k switch
    {
        KillerManner.Strangler => "the Strangler",
        KillerManner.Poisoner => "the Poisoner",
        KillerManner.Butcher => "the Butcher",
        KillerManner.Shadow => "the Shadow",
        KillerManner.Preacher => "the Preacher",
        _ => "the Framer",
    };

    public static string MannerDescription(KillerManner k) => k switch
    {
        KillerManner.Strangler => "Once, the Confessor will see you as a plain Villager.",
        KillerManner.Poisoner => "Your victims die the night after you poison them — unless someone protects them that night.",
        KillerManner.Butcher => "The Healer cannot stop your cleaver.",
        KillerManner.Shadow => "The Beggar and the Tracker never see you.",
        KillerManner.Preacher => "Votes against you count half. But the Confessor is beyond your reach.",
        _ => "Once, the Beggar or the Tracker will see someone else in your place.",
    };

    public static string EventName(TownEvent e) => e switch
    {
        TownEvent.Blizzard => "Blizzard",
        TownEvent.FullMoon => "Full moon",
        TownEvent.Fog => "Fog",
        TownEvent.Feast => "Feast day",
        TownEvent.WitchHunt => "Witch hunt",
        TownEvent.PlagueMark => "Plague mark",
        TownEvent.MarketDay => "Market day",
        _ => "",
    };

    public static string EventText(TownEvent e) => e switch
    {
        TownEvent.Blizzard => "A blizzard is coming. Tonight nobody will leave their house — not even the Killer.",
        TownEvent.FullMoon => "Tonight the moon is full. The Killer will be hungry: two will die.",
        TownEvent.Fog => "Fog rolls in from the marsh. Nobody will see clearly today or tonight.",
        TownEvent.Feast => "It is a feast day. There will be no hanging today — and no blood tonight.",
        TownEvent.WitchHunt => "The village is out for blood. Today the two with the most votes will hang.",
        TownEvent.PlagueMark => "A plague mark was found on a door. That house cannot vote today.",
        TownEvent.MarketDay => "It is market day. There is time for one more round of talk.",
        _ => "",
    };
}
