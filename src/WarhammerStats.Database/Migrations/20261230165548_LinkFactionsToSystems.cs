using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WarhammerStats.Database.Migrations
{
    /// <inheritdoc />
    public partial class LinkFactionsToSystems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "id",
                table: "system_aliases",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:IdentitySequenceOptions", "'39', '1', '', '', 'False', '1'")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
                .OldAnnotation("Npgsql:IdentitySequenceOptions", "'32', '1', '', '', 'False', '1'")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddColumn<string>(
                name: "system_id",
                table: "factions",
                type: "text",
                nullable: false,
                defaultValue: "WH40K");

            migrationBuilder.AlterColumn<int>(
                name: "id",
                table: "faction_aliases",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:IdentitySequenceOptions", "'355', '1', '', '', 'False', '1'")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
                .OldAnnotation("Npgsql:IdentitySequenceOptions", "'210', '1', '', '', 'False', '1'")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "adepta_sororitas",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "adeptus_custodes",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "adeptus_mechanicus",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "aeldari",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "astra_militarum",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "black_templars",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "blood_angels",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "chaos_daemons",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "chaos_knights",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "chaos_space_marines",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "dark_angels",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "death_guard",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "deathwatch",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "drukhari",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "emperors_children",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "genestealer_cults",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "grey_knights",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "imperial_agents",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "imperial_knights",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "leagues_of_votann",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "necrons",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "orks",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "space_marines",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "space_wolves",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "tau_empire",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "thousand_sons",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "tyranids",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.UpdateData(
                table: "factions",
                keyColumn: "id",
                keyValue: "world_eaters",
                column: "system_id",
                value: "WH40K");

            migrationBuilder.InsertData(
                table: "factions",
                columns: new[] { "id", "group", "name", "parent_id", "sort_order", "system_id" },
                values: new object[,]
                {
                    { "kt_angels_of_death", "Imperium", "Angels of Death", null, 29, "KillTeam" },
                    { "kt_battleclade", "Imperium", "Battleclade", null, 30, "KillTeam" },
                    { "kt_blades_of_khaine", "Xenos", "Blades of Khaine", null, 59, "KillTeam" },
                    { "kt_blooded", "Chaos", "Blooded", null, 49, "KillTeam" },
                    { "kt_brood_brothers", "Xenos", "Brood Brothers", null, 65, "KillTeam" },
                    { "kt_canoptek_circle", "Xenos", "Canoptek Circle", null, 69, "KillTeam" },
                    { "kt_celestian_insidiants", "Imperium", "Celestian Insidiants", null, 31, "KillTeam" },
                    { "kt_chaos_cult", "Chaos", "Chaos Cult", null, 50, "KillTeam" },
                    { "kt_corsair_voidscarred", "Xenos", "Corsair Voidscarred", null, 60, "KillTeam" },
                    { "kt_death_korps", "Imperium", "Death Korps", null, 32, "KillTeam" },
                    { "kt_deathwatch", "Imperium", "Deathwatch", null, 33, "KillTeam" },
                    { "kt_elucidian_starstriders", "Imperium", "Elucidian Starstriders", null, 34, "KillTeam" },
                    { "kt_exaction_squad", "Imperium", "Exaction Squad", null, 35, "KillTeam" },
                    { "kt_exodite_dragon_masters", "Xenos", "Exodite Dragon Masters", null, 61, "KillTeam" },
                    { "kt_farstalker_kinband", "Xenos", "Farstalker Kinband", null, 74, "KillTeam" },
                    { "kt_fellgor_ravagers", "Chaos", "Fellgor Ravagers", null, 51, "KillTeam" },
                    { "kt_gellerpox_infected", "Chaos", "Gellerpox Infected", null, 52, "KillTeam" },
                    { "kt_goremongers", "Chaos", "Goremongers", null, 53, "KillTeam" },
                    { "kt_hand_of_the_archon", "Xenos", "Hand of the Archon", null, 62, "KillTeam" },
                    { "kt_hearthkyn_salvagers", "Xenos", "Hearthkyn Salvagers", null, 67, "KillTeam" },
                    { "kt_hernkyn_yaegirs", "Xenos", "Hernkyn Yaegirs", null, 68, "KillTeam" },
                    { "kt_hierotek_circle", "Xenos", "Hierotek Circle", null, 70, "KillTeam" },
                    { "kt_hunter_clade", "Imperium", "Hunter Clade", null, 36, "KillTeam" },
                    { "kt_imperial_navy_breachers", "Imperium", "Imperial Navy Breachers", null, 37, "KillTeam" },
                    { "kt_inquisitorial_agents", "Imperium", "Inquisitorial Agents", null, 38, "KillTeam" },
                    { "kt_kasrkin", "Imperium", "Kasrkin", null, 39, "KillTeam" },
                    { "kt_kommandos", "Xenos", "Kommandos", null, 71, "KillTeam" },
                    { "kt_legion_of_the_damned", "Imperium", "Legion of the Damned", null, 40, "KillTeam" },
                    { "kt_legionaries", "Chaos", "Legionaries", null, 54, "KillTeam" },
                    { "kt_mandrakes", "Xenos", "Mandrakes", null, 63, "KillTeam" },
                    { "kt_murderwing", "Chaos", "Murderwing", null, 55, "KillTeam" },
                    { "kt_nemesis_claw", "Chaos", "Nemesis Claw", null, 56, "KillTeam" },
                    { "kt_nobz_mob", "Xenos", "Nobz Mob", null, 72, "KillTeam" },
                    { "kt_novitiates", "Imperium", "Novitiates", null, 41, "KillTeam" },
                    { "kt_pathfinders", "Xenos", "Pathfinders", null, 75, "KillTeam" },
                    { "kt_phobos_strike_team", "Imperium", "Phobos Strike Team", null, 42, "KillTeam" },
                    { "kt_plague_marines", "Chaos", "Plague Marines", null, 57, "KillTeam" },
                    { "kt_ratlings", "Imperium", "Ratlings", null, 43, "KillTeam" },
                    { "kt_raveners", "Xenos", "Raveners", null, 78, "KillTeam" },
                    { "kt_sanctifiers", "Imperium", "Sanctifiers", null, 44, "KillTeam" },
                    { "kt_scout_squad", "Imperium", "Scout Squad", null, 45, "KillTeam" },
                    { "kt_spectre_squad", "Imperium", "Spectre Squad", null, 46, "KillTeam" },
                    { "kt_tempestus_aquilons", "Imperium", "Tempestus Aquilons", null, 47, "KillTeam" },
                    { "kt_vespid_stingwings", "Xenos", "Vespid Stingwings", null, 76, "KillTeam" },
                    { "kt_void_dancer_troupe", "Xenos", "Void-Dancer Troupe", null, 64, "KillTeam" },
                    { "kt_warpcoven", "Chaos", "Warpcoven", null, 58, "KillTeam" },
                    { "kt_wolf_scouts", "Imperium", "Wolf Scouts", null, 48, "KillTeam" },
                    { "kt_wrecka_krew", "Xenos", "Wrecka Krew", null, 73, "KillTeam" },
                    { "kt_wyrmblade", "Xenos", "Wyrmblade", null, 66, "KillTeam" },
                    { "kt_xv26_stealth_battlesuits", "Xenos", "XV26 Stealth Battlesuits", null, 77, "KillTeam" }
                });

            migrationBuilder.UpdateData(
                table: "game_systems",
                keyColumn: "id",
                keyValue: "Other",
                column: "sort_order",
                value: 6);

            migrationBuilder.InsertData(
                table: "game_systems",
                columns: new[] { "id", "name", "sort_order" },
                values: new object[] { "StarCraft", "StarCraft", 5 });

            migrationBuilder.UpdateData(
                table: "system_aliases",
                keyColumn: "id",
                keyValue: 30,
                column: "system_id",
                value: "StarCraft");

            migrationBuilder.UpdateData(
                table: "system_aliases",
                keyColumn: "id",
                keyValue: 31,
                column: "system_id",
                value: "StarCraft");

            migrationBuilder.InsertData(
                table: "faction_aliases",
                columns: new[] { "id", "alias", "faction_id" },
                values: new object[,]
                {
                    { 210, "angel of death", "kt_angels_of_death" },
                    { 211, "aod", "kt_angels_of_death" },
                    { 212, "intercessors", "kt_angels_of_death" },
                    { 213, "ангелы смерти", "kt_angels_of_death" },
                    { 214, "интерцессоры", "kt_angels_of_death" },
                    { 215, "battle clade", "kt_battleclade" },
                    { 216, "баттлклейд", "kt_battleclade" },
                    { 217, "celestians", "kt_celestian_insidiants" },
                    { 218, "insidiants", "kt_celestian_insidiants" },
                    { 219, "целестианки", "kt_celestian_insidiants" },
                    { 220, "инсидианты", "kt_celestian_insidiants" },
                    { 221, "death korps of krieg", "kt_death_korps" },
                    { 222, "krieg", "kt_death_korps" },
                    { 223, "dkok", "kt_death_korps" },
                    { 224, "корпус смерти", "kt_death_korps" },
                    { 225, "криг", "kt_death_korps" },
                    { 226, "криговцы", "kt_death_korps" },
                    { 227, "death watch", "kt_deathwatch" },
                    { 228, "dw", "kt_deathwatch" },
                    { 229, "караул смерти", "kt_deathwatch" },
                    { 230, "дезвотч", "kt_deathwatch" },
                    { 231, "детвотч", "kt_deathwatch" },
                    { 232, "starstriders", "kt_elucidian_starstriders" },
                    { 233, "rogue trader", "kt_elucidian_starstriders" },
                    { 234, "старстрайдеры", "kt_elucidian_starstriders" },
                    { 235, "вольный торговец", "kt_elucidian_starstriders" },
                    { 236, "adeptus arbites", "kt_exaction_squad" },
                    { 237, "arbites", "kt_exaction_squad" },
                    { 238, "арбитры", "kt_exaction_squad" },
                    { 239, "арбитес", "kt_exaction_squad" },
                    { 240, "skitarii", "kt_hunter_clade" },
                    { 241, "скитарии", "kt_hunter_clade" },
                    { 242, "хантер клейд", "kt_hunter_clade" },
                    { 243, "navy breachers", "kt_imperial_navy_breachers" },
                    { 244, "breachers", "kt_imperial_navy_breachers" },
                    { 245, "имперский флот", "kt_imperial_navy_breachers" },
                    { 246, "бричеры", "kt_imperial_navy_breachers" },
                    { 247, "inquisition", "kt_inquisitorial_agents" },
                    { 248, "инквизиция", "kt_inquisitorial_agents" },
                    { 249, "агенты инквизиции", "kt_inquisitorial_agents" },
                    { 250, "касркин", "kt_kasrkin" },
                    { 251, "каскрин", "kt_kasrkin" },
                    { 252, "lotd", "kt_legion_of_the_damned" },
                    { 253, "легион проклятых", "kt_legion_of_the_damned" },
                    { 254, "новициатки", "kt_novitiates" },
                    { 255, "послушницы", "kt_novitiates" },
                    { 256, "phobos", "kt_phobos_strike_team" },
                    { 257, "фобос", "kt_phobos_strike_team" },
                    { 258, "ратлинги", "kt_ratlings" },
                    { 259, "санктифаеры", "kt_sanctifiers" },
                    { 260, "scouts", "kt_scout_squad" },
                    { 261, "скауты", "kt_scout_squad" },
                    { 262, "spectres", "kt_spectre_squad" },
                    { 263, "спектры", "kt_spectre_squad" },
                    { 264, "aquilons", "kt_tempestus_aquilons" },
                    { 265, "аквилоны", "kt_tempestus_aquilons" },
                    { 266, "волчьи скауты", "kt_wolf_scouts" },
                    { 267, "traitor guard", "kt_blooded" },
                    { 268, "блудед", "kt_blooded" },
                    { 269, "гвардия предателей", "kt_blooded" },
                    { 270, "cultists", "kt_chaos_cult" },
                    { 271, "культ хаоса", "kt_chaos_cult" },
                    { 272, "культисты", "kt_chaos_cult" },
                    { 273, "fellgor", "kt_fellgor_ravagers" },
                    { 274, "beastmen", "kt_fellgor_ravagers" },
                    { 275, "феллгоры", "kt_fellgor_ravagers" },
                    { 276, "зверолюды", "kt_fellgor_ravagers" },
                    { 277, "gellerpox", "kt_gellerpox_infected" },
                    { 278, "геллерпокс", "kt_gellerpox_infected" },
                    { 279, "горемонгеры", "kt_goremongers" },
                    { 280, "legionary", "kt_legionaries" },
                    { 281, "легионеры", "kt_legionaries" },
                    { 282, "murder wing", "kt_murderwing" },
                    { 283, "мердервинг", "kt_murderwing" },
                    { 284, "night lords", "kt_nemesis_claw" },
                    { 285, "повелители ночи", "kt_nemesis_claw" },
                    { 286, "немезис кло", "kt_nemesis_claw" },
                    { 287, "чумные десантники", "kt_plague_marines" },
                    { 288, "плаг марины", "kt_plague_marines" },
                    { 289, "плагмарины", "kt_plague_marines" },
                    { 290, "warp coven", "kt_warpcoven" },
                    { 291, "thousand sons", "kt_warpcoven" },
                    { 292, "тысяча сынов", "kt_warpcoven" },
                    { 293, "варпковен", "kt_warpcoven" },
                    { 294, "aspect warriors", "kt_blades_of_khaine" },
                    { 295, "клинки кхейна", "kt_blades_of_khaine" },
                    { 296, "аспектные воины", "kt_blades_of_khaine" },
                    { 297, "corsairs", "kt_corsair_voidscarred" },
                    { 298, "voidscarred", "kt_corsair_voidscarred" },
                    { 299, "корсары", "kt_corsair_voidscarred" },
                    { 300, "exodites", "kt_exodite_dragon_masters" },
                    { 301, "dragon masters", "kt_exodite_dragon_masters" },
                    { 302, "экзодиты", "kt_exodite_dragon_masters" },
                    { 303, "kabalites", "kt_hand_of_the_archon" },
                    { 304, "рука архонта", "kt_hand_of_the_archon" },
                    { 305, "кабалиты", "kt_hand_of_the_archon" },
                    { 306, "мандрейки", "kt_mandrakes" },
                    { 307, "мандрагоры", "kt_mandrakes" },
                    { 308, "void dancers", "kt_void_dancer_troupe" },
                    { 309, "harlequins", "kt_void_dancer_troupe" },
                    { 310, "арлекины", "kt_void_dancer_troupe" },
                    { 311, "братья по выводку", "kt_brood_brothers" },
                    { 312, "вирмблейд", "kt_wyrmblade" },
                    { 313, "hearthkyn", "kt_hearthkyn_salvagers" },
                    { 314, "salvagers", "kt_hearthkyn_salvagers" },
                    { 315, "hernkyn", "kt_hernkyn_yaegirs" },
                    { 316, "yaegirs", "kt_hernkyn_yaegirs" },
                    { 317, "егеря", "kt_hernkyn_yaegirs" },
                    { 318, "canoptek", "kt_canoptek_circle" },
                    { 319, "каноптек", "kt_canoptek_circle" },
                    { 320, "hierotek", "kt_hierotek_circle" },
                    { 321, "иеротек", "kt_hierotek_circle" },
                    { 322, "хиеротек", "kt_hierotek_circle" },
                    { 323, "commandos", "kt_kommandos" },
                    { 324, "коммандос", "kt_kommandos" },
                    { 325, "nobz", "kt_nobz_mob" },
                    { 326, "нобы", "kt_nobz_mob" },
                    { 327, "wrecka", "kt_wrecka_krew" },
                    { 328, "врека", "kt_wrecka_krew" },
                    { 329, "farstalkers", "kt_farstalker_kinband" },
                    { 330, "kroot", "kt_farstalker_kinband" },
                    { 331, "кроот", "kt_farstalker_kinband" },
                    { 332, "фарсталкеры", "kt_farstalker_kinband" },
                    { 333, "патфайндеры", "kt_pathfinders" },
                    { 334, "следопыты", "kt_pathfinders" },
                    { 335, "vespid", "kt_vespid_stingwings" },
                    { 336, "веспиды", "kt_vespid_stingwings" },
                    { 337, "stealth battlesuits", "kt_xv26_stealth_battlesuits" },
                    { 338, "stealth suits", "kt_xv26_stealth_battlesuits" },
                    { 339, "xv26", "kt_xv26_stealth_battlesuits" },
                    { 340, "стелсы", "kt_xv26_stealth_battlesuits" },
                    { 341, "равенеры", "kt_raveners" }
                });

            migrationBuilder.InsertData(
                table: "factions",
                columns: new[] { "id", "group", "name", "parent_id", "sort_order", "system_id" },
                values: new object[,]
                {
                    { "sc_protoss", "StarCraft", "Protoss", null, 81, "StarCraft" },
                    { "sc_terran", "StarCraft", "Terran", null, 79, "StarCraft" },
                    { "sc_zerg", "StarCraft", "Zerg", null, 80, "StarCraft" }
                });

            migrationBuilder.InsertData(
                table: "system_aliases",
                columns: new[] { "id", "alias", "system_id" },
                values: new object[,]
                {
                    { 32, "star craft", "StarCraft" },
                    { 33, "terran", "StarCraft" },
                    { 34, "zerg", "StarCraft" },
                    { 35, "protoss", "StarCraft" },
                    { 36, "терран", "StarCraft" },
                    { 37, "зерг", "StarCraft" },
                    { 38, "протос", "StarCraft" }
                });

            migrationBuilder.InsertData(
                table: "faction_aliases",
                columns: new[] { "id", "alias", "faction_id" },
                values: new object[,]
                {
                    { 342, "терраны", "sc_terran" },
                    { 343, "raynor's raiders", "sc_terran" },
                    { 344, "рейдеры рейнора", "sc_terran" },
                    { 345, "зерги", "sc_zerg" },
                    { 346, "kerrigan's swarm", "sc_zerg" },
                    { 347, "рой керриган", "sc_zerg" },
                    { 348, "протоссы", "sc_protoss" },
                    { 349, "тоссы", "sc_protoss" },
                    { 350, "daelaam", "sc_protoss" },
                    { 351, "tal'darim", "sc_protoss" },
                    { 352, "талдарим", "sc_protoss" },
                    { 353, "nerazim", "sc_protoss" },
                    { 354, "неразим", "sc_protoss" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_factions_system_id",
                table: "factions",
                column: "system_id");

            migrationBuilder.AddForeignKey(
                name: "FK_factions_game_systems_system_id",
                table: "factions",
                column: "system_id",
                principalTable: "game_systems",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_factions_game_systems_system_id",
                table: "factions");

            migrationBuilder.DropIndex(
                name: "IX_factions_system_id",
                table: "factions");

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 210);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 211);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 212);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 213);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 214);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 215);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 216);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 217);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 218);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 219);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 220);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 221);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 222);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 223);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 224);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 225);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 226);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 227);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 228);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 229);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 230);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 231);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 232);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 233);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 234);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 235);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 236);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 237);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 238);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 239);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 240);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 241);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 242);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 243);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 244);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 245);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 246);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 247);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 248);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 249);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 250);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 251);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 252);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 253);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 254);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 255);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 256);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 257);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 258);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 259);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 260);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 261);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 262);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 263);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 264);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 265);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 266);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 267);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 268);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 269);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 270);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 271);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 272);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 273);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 274);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 275);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 276);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 277);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 278);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 279);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 280);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 281);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 282);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 283);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 284);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 285);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 286);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 287);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 288);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 289);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 290);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 291);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 292);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 293);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 294);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 295);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 296);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 297);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 298);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 299);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 300);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 301);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 302);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 303);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 304);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 305);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 306);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 307);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 308);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 309);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 310);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 311);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 312);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 313);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 314);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 315);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 316);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 317);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 318);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 319);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 320);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 321);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 322);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 323);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 324);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 325);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 326);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 327);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 328);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 329);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 330);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 331);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 332);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 333);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 334);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 335);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 336);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 337);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 338);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 339);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 340);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 341);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 342);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 343);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 344);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 345);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 346);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 347);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 348);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 349);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 350);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 351);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 352);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 353);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 354);

            migrationBuilder.DeleteData(
                table: "system_aliases",
                keyColumn: "id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "system_aliases",
                keyColumn: "id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "system_aliases",
                keyColumn: "id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "system_aliases",
                keyColumn: "id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "system_aliases",
                keyColumn: "id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "system_aliases",
                keyColumn: "id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "system_aliases",
                keyColumn: "id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_angels_of_death");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_battleclade");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_blades_of_khaine");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_blooded");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_brood_brothers");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_canoptek_circle");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_celestian_insidiants");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_chaos_cult");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_corsair_voidscarred");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_death_korps");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_deathwatch");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_elucidian_starstriders");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_exaction_squad");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_exodite_dragon_masters");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_farstalker_kinband");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_fellgor_ravagers");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_gellerpox_infected");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_goremongers");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_hand_of_the_archon");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_hearthkyn_salvagers");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_hernkyn_yaegirs");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_hierotek_circle");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_hunter_clade");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_imperial_navy_breachers");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_inquisitorial_agents");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_kasrkin");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_kommandos");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_legion_of_the_damned");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_legionaries");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_mandrakes");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_murderwing");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_nemesis_claw");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_nobz_mob");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_novitiates");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_pathfinders");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_phobos_strike_team");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_plague_marines");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_ratlings");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_raveners");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_sanctifiers");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_scout_squad");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_spectre_squad");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_tempestus_aquilons");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_vespid_stingwings");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_void_dancer_troupe");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_warpcoven");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_wolf_scouts");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_wrecka_krew");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_wyrmblade");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "kt_xv26_stealth_battlesuits");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "sc_protoss");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "sc_terran");

            migrationBuilder.DeleteData(
                table: "factions",
                keyColumn: "id",
                keyValue: "sc_zerg");

            migrationBuilder.DeleteData(
                table: "game_systems",
                keyColumn: "id",
                keyValue: "StarCraft");

            migrationBuilder.DropColumn(
                name: "system_id",
                table: "factions");

            migrationBuilder.AlterColumn<int>(
                name: "id",
                table: "system_aliases",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:IdentitySequenceOptions", "'32', '1', '', '', 'False', '1'")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
                .OldAnnotation("Npgsql:IdentitySequenceOptions", "'39', '1', '', '', 'False', '1'")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AlterColumn<int>(
                name: "id",
                table: "faction_aliases",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:IdentitySequenceOptions", "'210', '1', '', '', 'False', '1'")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
                .OldAnnotation("Npgsql:IdentitySequenceOptions", "'355', '1', '', '', 'False', '1'")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.UpdateData(
                table: "game_systems",
                keyColumn: "id",
                keyValue: "Other",
                column: "sort_order",
                value: 5);

            migrationBuilder.UpdateData(
                table: "system_aliases",
                keyColumn: "id",
                keyValue: 30,
                column: "system_id",
                value: "Other");

            migrationBuilder.UpdateData(
                table: "system_aliases",
                keyColumn: "id",
                keyValue: 31,
                column: "system_id",
                value: "Other");
        }
    }
}
