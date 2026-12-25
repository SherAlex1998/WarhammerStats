using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WarhammerStats.Database.Migrations
{
    /// <inheritdoc />
    public partial class InitialReferenceData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "factions",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    group = table.Column<string>(type: "text", nullable: false),
                    parent_id = table.Column<string>(type: "text", nullable: true),
                    sort_order = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_factions", x => x.id);
                    table.ForeignKey(
                        name: "FK_factions_factions_parent_id",
                        column: x => x.parent_id,
                        principalTable: "factions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "game_systems",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_game_systems", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "faction_aliases",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'208', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    faction_id = table.Column<string>(type: "text", nullable: false),
                    alias = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_faction_aliases", x => x.id);
                    table.ForeignKey(
                        name: "FK_faction_aliases_factions_faction_id",
                        column: x => x.faction_id,
                        principalTable: "factions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "system_aliases",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'32', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    system_id = table.Column<string>(type: "text", nullable: false),
                    alias = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_system_aliases", x => x.id);
                    table.ForeignKey(
                        name: "FK_system_aliases_game_systems_system_id",
                        column: x => x.system_id,
                        principalTable: "game_systems",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "factions",
                columns: new[] { "id", "group", "name", "parent_id", "sort_order" },
                values: new object[,]
                {
                    { "adepta_sororitas", "Imperium", "Adepta Sororitas", null, 9 },
                    { "adeptus_custodes", "Imperium", "Adeptus Custodes", null, 8 },
                    { "adeptus_mechanicus", "Imperium", "Adeptus Mechanicus", null, 10 },
                    { "aeldari", "Xenos", "Aeldari", null, 21 },
                    { "astra_militarum", "Imperium", "Astra Militarum", null, 11 },
                    { "chaos_daemons", "Chaos", "Chaos Daemons", null, 19 },
                    { "chaos_knights", "Chaos", "Chaos Knights", null, 20 },
                    { "chaos_space_marines", "Chaos", "Chaos Space Marines", null, 14 },
                    { "death_guard", "Chaos", "Death Guard", null, 15 },
                    { "drukhari", "Xenos", "Drukhari", null, 22 },
                    { "emperors_children", "Chaos", "Emperor's Children", null, 18 },
                    { "genestealer_cults", "Xenos", "Genestealer Cults", null, 27 },
                    { "grey_knights", "Imperium", "Grey Knights", null, 7 },
                    { "imperial_agents", "Imperium", "Imperial Agents", null, 13 },
                    { "imperial_knights", "Imperium", "Imperial Knights", null, 12 },
                    { "leagues_of_votann", "Xenos", "Leagues of Votann", null, 28 },
                    { "necrons", "Xenos", "Necrons", null, 23 },
                    { "orks", "Xenos", "Orks", null, 24 },
                    { "space_marines", "Imperium", "Space Marines", null, 1 },
                    { "tau_empire", "Xenos", "T'au Empire", null, 25 },
                    { "thousand_sons", "Chaos", "Thousand Sons", null, 16 },
                    { "tyranids", "Xenos", "Tyranids", null, 26 },
                    { "world_eaters", "Chaos", "World Eaters", null, 17 }
                });

            migrationBuilder.InsertData(
                table: "game_systems",
                columns: new[] { "id", "name", "sort_order" },
                values: new object[,]
                {
                    { "AoS", "Age of Sigmar", 3 },
                    { "HorusHeresy", "Horus Heresy", 4 },
                    { "KillTeam", "Kill Team", 2 },
                    { "Other", "Другая игра", 5 },
                    { "WH40K", "Warhammer 40,000", 1 }
                });

            migrationBuilder.InsertData(
                table: "faction_aliases",
                columns: new[] { "id", "alias", "faction_id" },
                values: new object[,]
                {
                    { 1, "space marines", "space_marines" },
                    { 2, "adeptus astartes", "space_marines" },
                    { 3, "astartes", "space_marines" },
                    { 4, "sm", "space_marines" },
                    { 5, "см", "space_marines" },
                    { 6, "космодесант", "space_marines" },
                    { 7, "космодесантники", "space_marines" },
                    { 8, "спейс марины", "space_marines" },
                    { 9, "марины", "space_marines" },
                    { 10, "адептус астартес", "space_marines" },
                    { 11, "ультрамарины", "space_marines" },
                    { 12, "ultramarines", "space_marines" },
                    { 13, "имперские кулаки", "space_marines" },
                    { 14, "imperial fists", "space_marines" },
                    { 15, "железные руки", "space_marines" },
                    { 16, "iron hands", "space_marines" },
                    { 17, "гвардия ворона", "space_marines" },
                    { 18, "raven guard", "space_marines" },
                    { 19, "саламандры", "space_marines" },
                    { 20, "salamanders", "space_marines" },
                    { 21, "белые шрамы", "space_marines" },
                    { 22, "white scars", "space_marines" },
                    { 51, "grey knights", "grey_knights" },
                    { 52, "gk", "grey_knights" },
                    { 53, "гк", "grey_knights" },
                    { 54, "серые рыцари", "grey_knights" },
                    { 55, "грей найты", "grey_knights" },
                    { 56, "серые", "grey_knights" },
                    { 57, "adeptus custodes", "adeptus_custodes" },
                    { 58, "custodes", "adeptus_custodes" },
                    { 59, "кастодес", "adeptus_custodes" },
                    { 60, "кустодес", "adeptus_custodes" },
                    { 61, "кастодесы", "adeptus_custodes" },
                    { 62, "кастодиан", "adeptus_custodes" },
                    { 63, "кастодианы", "adeptus_custodes" },
                    { 64, "кустодии", "adeptus_custodes" },
                    { 65, "кусты", "adeptus_custodes" },
                    { 66, "адептус кустодес", "adeptus_custodes" },
                    { 67, "адептус кастодес", "adeptus_custodes" },
                    { 68, "золотые", "adeptus_custodes" },
                    { 69, "adepta sororitas", "adepta_sororitas" },
                    { 70, "sisters of battle", "adepta_sororitas" },
                    { 71, "sob", "adepta_sororitas" },
                    { 72, "сестры битвы", "adepta_sororitas" },
                    { 73, "сестры", "adepta_sororitas" },
                    { 74, "сороритас", "adepta_sororitas" },
                    { 75, "адепта сороритас", "adepta_sororitas" },
                    { 76, "adeptus mechanicus", "adeptus_mechanicus" },
                    { 77, "admech", "adeptus_mechanicus" },
                    { 78, "адмех", "adeptus_mechanicus" },
                    { 79, "адептус механикус", "adeptus_mechanicus" },
                    { 80, "механикус", "adeptus_mechanicus" },
                    { 81, "техножрецы", "adeptus_mechanicus" },
                    { 82, "astra militarum", "astra_militarum" },
                    { 83, "imperial guard", "astra_militarum" },
                    { 84, "am", "astra_militarum" },
                    { 85, "ig", "astra_militarum" },
                    { 86, "ам", "astra_militarum" },
                    { 87, "иг", "astra_militarum" },
                    { 88, "астра милитарум", "astra_militarum" },
                    { 89, "имперская гвардия", "astra_militarum" },
                    { 90, "гвардия", "astra_militarum" },
                    { 91, "гвардейцы", "astra_militarum" },
                    { 92, "империал гвард", "astra_militarum" },
                    { 93, "imperial knights", "imperial_knights" },
                    { 94, "ik", "imperial_knights" },
                    { 95, "ик", "imperial_knights" },
                    { 96, "имперские рыцари", "imperial_knights" },
                    { 97, "рыцари империума", "imperial_knights" },
                    { 98, "квесторы", "imperial_knights" },
                    { 99, "imperial agents", "imperial_agents" },
                    { 100, "agents of the imperium", "imperial_agents" },
                    { 101, "агенты империума", "imperial_agents" },
                    { 102, "агенты", "imperial_agents" },
                    { 103, "инквизиция", "imperial_agents" },
                    { 104, "inquisition", "imperial_agents" },
                    { 105, "chaos space marines", "chaos_space_marines" },
                    { 106, "heretic astartes", "chaos_space_marines" },
                    { 107, "csm", "chaos_space_marines" },
                    { 108, "хсм", "chaos_space_marines" },
                    { 109, "космодесант хаоса", "chaos_space_marines" },
                    { 110, "десант хаоса", "chaos_space_marines" },
                    { 111, "хаос марины", "chaos_space_marines" },
                    { 112, "хаоситы", "chaos_space_marines" },
                    { 113, "еретики астартес", "chaos_space_marines" },
                    { 114, "черный легион", "chaos_space_marines" },
                    { 115, "black legion", "chaos_space_marines" },
                    { 116, "death guard", "death_guard" },
                    { 117, "dg", "death_guard" },
                    { 118, "дг", "death_guard" },
                    { 119, "гвардия смерти", "death_guard" },
                    { 120, "нурглиты", "death_guard" },
                    { 121, "дез гвард", "death_guard" },
                    { 122, "thousand sons", "thousand_sons" },
                    { 123, "tsons", "thousand_sons" },
                    { 124, "ts", "thousand_sons" },
                    { 125, "тс", "thousand_sons" },
                    { 126, "тысяча сынов", "thousand_sons" },
                    { 127, "тсоны", "thousand_sons" },
                    { 128, "тысячники", "thousand_sons" },
                    { 129, "world eaters", "world_eaters" },
                    { 130, "пожиратели миров", "world_eaters" },
                    { 131, "пожиратели", "world_eaters" },
                    { 132, "кхорниты", "world_eaters" },
                    { 133, "ворлд итеры", "world_eaters" },
                    { 134, "emperor's children", "emperors_children" },
                    { 135, "emperors children", "emperors_children" },
                    { 136, "ec", "emperors_children" },
                    { 137, "дети императора", "emperors_children" },
                    { 138, "слаанешиты", "emperors_children" },
                    { 139, "chaos daemons", "chaos_daemons" },
                    { 140, "daemons", "chaos_daemons" },
                    { 141, "legiones daemonica", "chaos_daemons" },
                    { 142, "демоны", "chaos_daemons" },
                    { 143, "демоны хаоса", "chaos_daemons" },
                    { 144, "хаос демоны", "chaos_daemons" },
                    { 145, "chaos knights", "chaos_knights" },
                    { 146, "ck", "chaos_knights" },
                    { 147, "хк", "chaos_knights" },
                    { 148, "рыцари хаоса", "chaos_knights" },
                    { 149, "хаос рыцари", "chaos_knights" },
                    { 150, "aeldari", "aeldari" },
                    { 151, "eldar", "aeldari" },
                    { 152, "craftworlds", "aeldari" },
                    { 153, "эльдары", "aeldari" },
                    { 154, "эльдар", "aeldari" },
                    { 155, "альдари", "aeldari" },
                    { 156, "аэльдари", "aeldari" },
                    { 157, "искусственные миры", "aeldari" },
                    { 158, "арлекины", "aeldari" },
                    { 159, "harlequins", "aeldari" },
                    { 160, "инари", "aeldari" },
                    { 161, "ynnari", "aeldari" },
                    { 162, "элды", "aeldari" },
                    { 163, "drukhari", "drukhari" },
                    { 164, "dark eldar", "drukhari" },
                    { 165, "друкхари", "drukhari" },
                    { 166, "друхари", "drukhari" },
                    { 167, "темные эльдары", "drukhari" },
                    { 168, "дарк эльдары", "drukhari" },
                    { 169, "комморра", "drukhari" },
                    { 170, "necrons", "necrons" },
                    { 171, "некроны", "necrons" },
                    { 172, "некры", "necrons" },
                    { 173, "нек", "necrons" },
                    { 174, "некрончики", "necrons" },
                    { 175, "orks", "orks" },
                    { 176, "orcs", "orks" },
                    { 177, "орки", "orks" },
                    { 178, "орочки", "orks" },
                    { 179, "зеленые", "orks" },
                    { 180, "waaagh", "orks" },
                    { 181, "t'au", "tau_empire" },
                    { 182, "tau", "tau_empire" },
                    { 183, "t'au empire", "tau_empire" },
                    { 184, "tau empire", "tau_empire" },
                    { 185, "тау", "tau_empire" },
                    { 186, "т'ау", "tau_empire" },
                    { 187, "империя тау", "tau_empire" },
                    { 188, "tyranids", "tyranids" },
                    { 189, "nids", "tyranids" },
                    { 190, "тираниды", "tyranids" },
                    { 191, "ниды", "tyranids" },
                    { 192, "жуки", "tyranids" },
                    { 193, "genestealer cults", "genestealer_cults" },
                    { 194, "gsc", "genestealer_cults" },
                    { 195, "гск", "genestealer_cults" },
                    { 196, "культ генокрадов", "genestealer_cults" },
                    { 197, "культы генокрадов", "genestealer_cults" },
                    { 198, "генокрады", "genestealer_cults" },
                    { 199, "leagues of votann", "leagues_of_votann" },
                    { 200, "votann", "leagues_of_votann" },
                    { 201, "lov", "leagues_of_votann" },
                    { 202, "вотанн", "leagues_of_votann" },
                    { 203, "вотан", "leagues_of_votann" },
                    { 204, "лиги вотанна", "leagues_of_votann" },
                    { 205, "сквоты", "leagues_of_votann" },
                    { 206, "скваты", "leagues_of_votann" },
                    { 207, "гномы", "leagues_of_votann" }
                });

            migrationBuilder.InsertData(
                table: "factions",
                columns: new[] { "id", "group", "name", "parent_id", "sort_order" },
                values: new object[,]
                {
                    { "black_templars", "Imperium", "Black Templars", "space_marines", 5 },
                    { "blood_angels", "Imperium", "Blood Angels", "space_marines", 2 },
                    { "dark_angels", "Imperium", "Dark Angels", "space_marines", 3 },
                    { "deathwatch", "Imperium", "Deathwatch", "space_marines", 6 },
                    { "space_wolves", "Imperium", "Space Wolves", "space_marines", 4 }
                });

            migrationBuilder.InsertData(
                table: "system_aliases",
                columns: new[] { "id", "alias", "system_id" },
                values: new object[,]
                {
                    { 1, "40k", "WH40K" },
                    { 2, "40к", "WH40K" },
                    { 3, "40000", "WH40K" },
                    { 4, "wh40", "WH40K" },
                    { 5, "w40", "WH40K" },
                    { 6, "war40", "WH40K" },
                    { 7, "вх40", "WH40K" },
                    { 8, "warhammer 40", "WH40K" },
                    { 9, "вархаммер 40", "WH40K" },
                    { 10, "ваха", "WH40K" },
                    { 11, "kill team", "KillTeam" },
                    { 12, "killteam", "KillTeam" },
                    { 13, "килл тим", "KillTeam" },
                    { 14, "кил тим", "KillTeam" },
                    { 15, "килтим", "KillTeam" },
                    { 16, "kt", "KillTeam" },
                    { 17, "кт", "KillTeam" },
                    { 18, "aos", "AoS" },
                    { 19, "аос", "AoS" },
                    { 20, "age of sigmar", "AoS" },
                    { 21, "сигмар", "AoS" },
                    { 22, "horus heresy", "HorusHeresy" },
                    { 23, "ересь хоруса", "HorusHeresy" },
                    { 24, "ересь", "HorusHeresy" },
                    { 25, "hh", "HorusHeresy" },
                    { 26, "некромунда", "Other" },
                    { 27, "necromunda", "Other" },
                    { 28, "blood bowl", "Other" },
                    { 29, "блад боул", "Other" },
                    { 30, "starcraft", "Other" },
                    { 31, "старкрафт", "Other" }
                });

            migrationBuilder.InsertData(
                table: "faction_aliases",
                columns: new[] { "id", "alias", "faction_id" },
                values: new object[,]
                {
                    { 23, "blood angels", "blood_angels" },
                    { 24, "ba", "blood_angels" },
                    { 25, "ба", "blood_angels" },
                    { 26, "кровавые ангелы", "blood_angels" },
                    { 27, "блад энджелы", "blood_angels" },
                    { 28, "бладики", "blood_angels" },
                    { 29, "dark angels", "dark_angels" },
                    { 30, "da", "dark_angels" },
                    { 31, "да", "dark_angels" },
                    { 32, "темные ангелы", "dark_angels" },
                    { 33, "дарк энджелы", "dark_angels" },
                    { 34, "дарк ангелы", "dark_angels" },
                    { 35, "space wolves", "space_wolves" },
                    { 36, "sw", "space_wolves" },
                    { 37, "св", "space_wolves" },
                    { 38, "космические волки", "space_wolves" },
                    { 39, "волки", "space_wolves" },
                    { 40, "спейс вульфы", "space_wolves" },
                    { 41, "black templars", "black_templars" },
                    { 42, "bt", "black_templars" },
                    { 43, "бт", "black_templars" },
                    { 44, "черные храмовники", "black_templars" },
                    { 45, "храмовники", "black_templars" },
                    { 46, "темплары", "black_templars" },
                    { 47, "deathwatch", "deathwatch" },
                    { 48, "dw", "deathwatch" },
                    { 49, "караул смерти", "deathwatch" },
                    { 50, "дезвоч", "deathwatch" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_faction_aliases_faction_id_alias",
                table: "faction_aliases",
                columns: new[] { "faction_id", "alias" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_factions_parent_id",
                table: "factions",
                column: "parent_id");

            migrationBuilder.CreateIndex(
                name: "IX_system_aliases_system_id_alias",
                table: "system_aliases",
                columns: new[] { "system_id", "alias" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "faction_aliases");

            migrationBuilder.DropTable(
                name: "system_aliases");

            migrationBuilder.DropTable(
                name: "factions");

            migrationBuilder.DropTable(
                name: "game_systems");
        }
    }
}
