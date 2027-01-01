namespace WarhammerStats.Database.ReferenceData;

public static partial class ReferenceDataSeed
{
    private static FactionEntity[] StarCraftFactions()
    {
        return
        [
            new FactionEntity { Id = "sc_terran", SystemId = "StarCraft", Name = "Terran", Group = "StarCraft", ParentId = null, SortOrder = 79 },
            new FactionEntity { Id = "sc_zerg", SystemId = "StarCraft", Name = "Zerg", Group = "StarCraft", ParentId = null, SortOrder = 80 },
            new FactionEntity { Id = "sc_protoss", SystemId = "StarCraft", Name = "Protoss", Group = "StarCraft", ParentId = null, SortOrder = 81 },
        ];
    }

    private static FactionAliasEntity[] StarCraftFactionAliases()
    {
        return
        [
            new FactionAliasEntity { Id = 342, FactionId = "sc_terran", Alias = "терраны" },
            new FactionAliasEntity { Id = 343, FactionId = "sc_terran", Alias = "raynor's raiders" },
            new FactionAliasEntity { Id = 344, FactionId = "sc_terran", Alias = "рейдеры рейнора" },
            new FactionAliasEntity { Id = 345, FactionId = "sc_zerg", Alias = "зерги" },
            new FactionAliasEntity { Id = 346, FactionId = "sc_zerg", Alias = "kerrigan's swarm" },
            new FactionAliasEntity { Id = 347, FactionId = "sc_zerg", Alias = "рой керриган" },
            new FactionAliasEntity { Id = 348, FactionId = "sc_protoss", Alias = "протоссы" },
            new FactionAliasEntity { Id = 349, FactionId = "sc_protoss", Alias = "тоссы" },
            new FactionAliasEntity { Id = 350, FactionId = "sc_protoss", Alias = "daelaam" },
            new FactionAliasEntity { Id = 351, FactionId = "sc_protoss", Alias = "tal'darim" },
            new FactionAliasEntity { Id = 352, FactionId = "sc_protoss", Alias = "талдарим" },
            new FactionAliasEntity { Id = 353, FactionId = "sc_protoss", Alias = "nerazim" },
            new FactionAliasEntity { Id = 354, FactionId = "sc_protoss", Alias = "неразим" },
        ];
    }
}
