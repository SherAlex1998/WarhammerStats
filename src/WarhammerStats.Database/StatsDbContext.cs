using Microsoft.EntityFrameworkCore;
using WarhammerStats.Database.Accounts;
using WarhammerStats.Database.Club;
using WarhammerStats.Database.Games;
using WarhammerStats.Database.Messages;
using WarhammerStats.Database.News;
using WarhammerStats.Database.ReferenceData;

namespace WarhammerStats.Database;

public sealed class StatsDbContext : DbContext
{
    public StatsDbContext(DbContextOptions<StatsDbContext> options) : base(options)
    {
    }

    public DbSet<FactionEntity> Factions { get; set; } = null!;
    public DbSet<FactionAliasEntity> FactionAliases { get; set; } = null!;
    public DbSet<GameSystemEntity> GameSystems { get; set; } = null!;
    public DbSet<SystemAliasEntity> SystemAliases { get; set; } = null!;
    public DbSet<GameWeekdayEntity> GameWeekdays { get; set; } = null!;
    public DbSet<WeekdayAliasEntity> WeekdayAliases { get; set; } = null!;
    public DbSet<MessageStatusEntity> MessageStatuses { get; set; } = null!;
    public DbSet<AccountEntity> Accounts { get; set; } = null!;
    public DbSet<SignInEntity> SignIns { get; set; } = null!;
    public DbSet<MessageEntity> Messages { get; set; } = null!;
    public DbSet<GameDayEntity> GameDays { get; set; } = null!;
    public DbSet<ClubTableEntity> ClubTables { get; set; } = null!;
    public DbSet<NewsPostEntity> NewsPosts { get; set; } = null!;
    public DbSet<GameEntity> Games { get; set; } = null!;
    public DbSet<GamePlayerEntity> GamePlayers { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureFactions(modelBuilder);
        ConfigureFactionAliases(modelBuilder);
        ConfigureGameSystems(modelBuilder);
        ConfigureSystemAliases(modelBuilder);
        ConfigureGameWeekdays(modelBuilder);
        ConfigureWeekdayAliases(modelBuilder);
        ConfigureMessageStatuses(modelBuilder);
        ConfigureAccounts(modelBuilder);
        ConfigureSignIns(modelBuilder);
        ConfigureMessages(modelBuilder);
        ConfigureGameDays(modelBuilder);
        ConfigureClubTables(modelBuilder);
        ConfigureGames(modelBuilder);
        ConfigureNews(modelBuilder);
        ConfigureGamePlayers(modelBuilder);
    }

    private static void ConfigureFactions(ModelBuilder modelBuilder)
    {
        var faction = modelBuilder.Entity<FactionEntity>();
        faction.ToTable("factions");
        faction.HasKey(row => row.Id);
        faction.Property(row => row.Id).HasColumnName("id");
        faction.Property(row => row.SystemId).HasColumnName("system_id").IsRequired();
        faction.Property(row => row.Name).HasColumnName("name").IsRequired();
        faction.Property(row => row.Group).HasColumnName("group").IsRequired();
        faction.Property(row => row.ParentId).HasColumnName("parent_id");
        faction.Property(row => row.SortOrder).HasColumnName("sort_order");
        faction.HasOne<GameSystemEntity>().WithMany().HasForeignKey(row => row.SystemId).OnDelete(DeleteBehavior.Restrict);
        faction.HasOne<FactionEntity>().WithMany().HasForeignKey(row => row.ParentId).OnDelete(DeleteBehavior.Restrict);
        faction.HasData(ReferenceDataSeed.Factions());
    }

    private static void ConfigureFactionAliases(ModelBuilder modelBuilder)
    {
        var alias = modelBuilder.Entity<FactionAliasEntity>();
        alias.ToTable("faction_aliases");
        alias.HasKey(row => row.Id);
        alias.Property(row => row.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn()
            .HasIdentityOptions(startValue: ReferenceDataSeed.FactionAliases().Max(row => row.Id) + 1);
        alias.Property(row => row.FactionId).HasColumnName("faction_id").IsRequired();
        alias.Property(row => row.Alias).HasColumnName("alias").IsRequired();
        alias.HasOne<FactionEntity>().WithMany().HasForeignKey(row => row.FactionId).OnDelete(DeleteBehavior.Cascade);
        alias.HasIndex(row => new { row.FactionId, row.Alias }).IsUnique();
        alias.HasData(ReferenceDataSeed.FactionAliases());
    }

    private static void ConfigureGameSystems(ModelBuilder modelBuilder)
    {
        var system = modelBuilder.Entity<GameSystemEntity>();
        system.ToTable("game_systems");
        system.HasKey(row => row.Id);
        system.Property(row => row.Id).HasColumnName("id");
        system.Property(row => row.Name).HasColumnName("name").IsRequired();
        system.Property(row => row.SortOrder).HasColumnName("sort_order");
        system.Property(row => row.HasTeams).HasColumnName("has_teams");
        system.Property(row => row.HasPoints).HasColumnName("has_points");
        system.HasData(ReferenceDataSeed.GameSystems());
    }

    private static void ConfigureSystemAliases(ModelBuilder modelBuilder)
    {
        var alias = modelBuilder.Entity<SystemAliasEntity>();
        alias.ToTable("system_aliases");
        alias.HasKey(row => row.Id);
        alias.Property(row => row.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn()
            .HasIdentityOptions(startValue: ReferenceDataSeed.SystemAliases().Max(row => row.Id) + 1);
        alias.Property(row => row.SystemId).HasColumnName("system_id").IsRequired();
        alias.Property(row => row.Alias).HasColumnName("alias").IsRequired();
        alias.HasOne<GameSystemEntity>().WithMany().HasForeignKey(row => row.SystemId).OnDelete(DeleteBehavior.Cascade);
        alias.HasIndex(row => new { row.SystemId, row.Alias }).IsUnique();
        alias.HasData(ReferenceDataSeed.SystemAliases());
    }

    private static void ConfigureGameWeekdays(ModelBuilder modelBuilder)
    {
        var weekdayNames = string.Join(", ", Enum.GetNames<DayOfWeek>().Select(name => $"'{name}'"));

        var weekday = modelBuilder.Entity<GameWeekdayEntity>();
        weekday.ToTable("game_weekdays", table => table.HasCheckConstraint("CK_game_weekdays_id", $"id IN ({weekdayNames})"));
        weekday.HasKey(row => row.Id);
        weekday.Property(row => row.Id).HasColumnName("id");
        weekday.Property(row => row.Name).HasColumnName("name").IsRequired();
        weekday.Property(row => row.SortOrder).HasColumnName("sort_order");
        weekday.HasData(ReferenceDataSeed.GameWeekdays());
    }

    private static void ConfigureWeekdayAliases(ModelBuilder modelBuilder)
    {
        var alias = modelBuilder.Entity<WeekdayAliasEntity>();
        alias.ToTable("weekday_aliases");
        alias.HasKey(row => row.Id);
        alias.Property(row => row.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn()
            .HasIdentityOptions(startValue: ReferenceDataSeed.WeekdayAliases().Max(row => row.Id) + 1);
        alias.Property(row => row.WeekdayId).HasColumnName("weekday_id").IsRequired();
        alias.Property(row => row.Alias).HasColumnName("alias").IsRequired();
        alias.HasOne<GameWeekdayEntity>().WithMany().HasForeignKey(row => row.WeekdayId).OnDelete(DeleteBehavior.Cascade);
        alias.HasIndex(row => new { row.WeekdayId, row.Alias }).IsUnique();
        alias.HasData(ReferenceDataSeed.WeekdayAliases());
    }

    private static void ConfigureMessageStatuses(ModelBuilder modelBuilder)
    {
        var status = modelBuilder.Entity<MessageStatusEntity>();
        status.ToTable("message_statuses");
        status.HasKey(row => row.Id);
        status.Property(row => row.Id).HasColumnName("id").HasConversion<string>();
        status.Property(row => row.Name).HasColumnName("name").IsRequired();
        status.Property(row => row.Description).HasColumnName("description").IsRequired();
        status.HasData(ReferenceDataSeed.MessageStatuses());
    }

    private static void ConfigureAccounts(ModelBuilder modelBuilder)
    {
        var account = modelBuilder.Entity<AccountEntity>();
        account.ToTable("accounts");
        account.HasKey(row => row.Id);
        account.Property(row => row.Id).HasColumnName("id");
        account.Property(row => row.Name).HasColumnName("name").IsRequired();
        account.Property(row => row.NameKey).HasColumnName("name_key").IsRequired();
        account.Property(row => row.ShowsNickname).HasColumnName("shows_nickname");
        account.Property(row => row.Role).HasColumnName("role").HasConversion<string>().IsRequired();
        account.Property(row => row.RegisteredAt).HasColumnName("registered_at");

        account.HasIndex(row => row.NameKey).IsUnique().HasFilter("registered_at IS NOT NULL");
    }

    private static void ConfigureSignIns(ModelBuilder modelBuilder)
    {
        var signIn = modelBuilder.Entity<SignInEntity>();
        signIn.ToTable("sign_ins");
        signIn.HasKey(row => row.Id);
        signIn.Property(row => row.Id).HasColumnName("id");
        signIn.Property(row => row.AccountId).HasColumnName("account_id");
        signIn.Property(row => row.Method).HasColumnName("method").IsRequired();
        signIn.Property(row => row.ExternalId).HasColumnName("external_id");
        signIn.Property(row => row.Nickname).HasColumnName("nickname");

        signIn.HasOne<AccountEntity>().WithMany().HasForeignKey(row => row.AccountId).OnDelete(DeleteBehavior.Cascade);
        signIn.HasIndex(row => new { row.Method, row.ExternalId }).IsUnique();
        signIn.HasIndex(row => new { row.Method, row.Nickname }).IsUnique().HasFilter("external_id IS NULL");
    }

    private static void ConfigureMessages(ModelBuilder modelBuilder)
    {
        var message = modelBuilder.Entity<MessageEntity>();
        message.ToTable("messages");
        message.HasKey(row => row.Id);
        message.Property(row => row.Id).HasColumnName("id");
        message.Property(row => row.TelegramMessageId).HasColumnName("telegram_message_id");
        message.Property(row => row.AuthorTelegramId).HasColumnName("author_telegram_id");
        message.Property(row => row.AuthorName).HasColumnName("author_name");
        message.Property(row => row.AuthorUsername).HasColumnName("author_username");
        message.Property(row => row.SentAt).HasColumnName("sent_at");
        message.Property(row => row.Text).HasColumnName("text").IsRequired();

        message.Property(row => row.Status).HasColumnName("status").HasConversion<string>().IsRequired();
        message.HasOne<MessageStatusEntity>().WithMany().HasForeignKey(row => row.Status).OnDelete(DeleteBehavior.Restrict);

        message.Property(row => row.Attempts).HasColumnName("attempts");
        message.Property(row => row.Problems).HasColumnName("problems");
        message.Property(row => row.ModelAnswers).HasColumnName("model_answers").HasColumnType("jsonb");
        message.Property(row => row.Error).HasColumnName("error");
        message.Property(row => row.ReceivedAt).HasColumnName("received_at").HasDefaultValueSql("now()");
        message.Property(row => row.ProcessingStartedAt).HasColumnName("processing_started_at");
        message.Property(row => row.ProcessedAt).HasColumnName("processed_at");

        message.HasIndex(row => row.TelegramMessageId).IsUnique();

        message.HasIndex(row => row.Status);
    }

    private static void ConfigureGameDays(ModelBuilder modelBuilder)
    {
        var gameDay = modelBuilder.Entity<GameDayEntity>();
        gameDay.ToTable("game_days");
        gameDay.HasKey(row => row.Date);
        gameDay.Property(row => row.Date).HasColumnName("date");
        gameDay.Property(row => row.IsCancelled).HasColumnName("is_cancelled").HasDefaultValue(false);
        gameDay.Property(row => row.Comment).HasColumnName("comment");
        gameDay.Property(row => row.Title).HasColumnName("title");
        gameDay.Property(row => row.Description).HasColumnName("description");
        gameDay.Property(row => row.IsBookingOpen).HasColumnName("is_booking_open").HasDefaultValue(true);
    }

    private static void ConfigureClubTables(ModelBuilder modelBuilder)
    {
        var table = modelBuilder.Entity<ClubTableEntity>();
        table.ToTable("club_tables");
        table.HasKey(row => row.Number);
        table.Property(row => row.Number).HasColumnName("number").ValueGeneratedNever();
        table.Property(row => row.ImageFile).HasColumnName("image_file");
        table.Property(row => row.IsHidden).HasColumnName("is_hidden").HasDefaultValue(false);
        table.HasData(ReferenceDataSeed.ClubTables());
    }

    private static void ConfigureGames(ModelBuilder modelBuilder)
    {
        var game = modelBuilder.Entity<GameEntity>();
        game.ToTable("games", table => table.HasCheckConstraint(
            "CK_games_active_has_table", "status <> 'Active' OR table_number IS NOT NULL"));
        game.HasKey(row => row.Id);
        game.Property(row => row.Id).HasColumnName("id");
        game.Property(row => row.MessageId).HasColumnName("message_id");
        game.Property(row => row.CreatedByAccountId).HasColumnName("created_by_account_id");
        game.Property(row => row.Status).HasColumnName("status").HasConversion<string>().IsRequired();
        game.Property(row => row.BookedAt).HasColumnName("booked_at");
        game.Property(row => row.GameDate).HasColumnName("game_date");
        game.Property(row => row.TableNumber).HasColumnName("table_number");
        game.Property(row => row.SystemId).HasColumnName("system_id");
        game.Property(row => row.Points).HasColumnName("points");
        game.Property(row => row.OpponentsNeeded).HasColumnName("opponents_needed");
        game.Property(row => row.IsCorrected).HasColumnName("is_corrected");

        game.HasOne<MessageEntity>().WithMany().HasForeignKey(row => row.MessageId).OnDelete(DeleteBehavior.Cascade);
        game.HasOne<AccountEntity>().WithMany().HasForeignKey(row => row.CreatedByAccountId).OnDelete(DeleteBehavior.Restrict);
        game.HasOne<GameDayEntity>().WithMany().HasForeignKey(row => row.GameDate).OnDelete(DeleteBehavior.Restrict);
        game.HasOne<GameSystemEntity>().WithMany().HasForeignKey(row => row.SystemId).OnDelete(DeleteBehavior.Restrict);

        game.HasIndex(row => new { row.GameDate, row.TableNumber }).IsUnique().HasFilter("status = 'Active'");
    }

    private static void ConfigureGamePlayers(ModelBuilder modelBuilder)
    {
        var player = modelBuilder.Entity<GamePlayerEntity>();
        player.ToTable("game_players");
        player.HasKey(row => row.Id);
        player.Property(row => row.Id).HasColumnName("id");
        player.Property(row => row.GameId).HasColumnName("game_id");
        player.Property(row => row.AccountId).HasColumnName("account_id");
        player.Property(row => row.Name).HasColumnName("name").IsRequired();
        player.Property(row => row.Side).HasColumnName("side");
        player.Property(row => row.FactionId).HasColumnName("faction_id");
        player.Property(row => row.FactionQuote).HasColumnName("faction_quote");

        player.HasOne<GameEntity>().WithMany().HasForeignKey(row => row.GameId).OnDelete(DeleteBehavior.Cascade);
        player.HasOne<AccountEntity>().WithMany().HasForeignKey(row => row.AccountId).OnDelete(DeleteBehavior.Restrict);
        player.HasOne<FactionEntity>().WithMany().HasForeignKey(row => row.FactionId).OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureNews(ModelBuilder modelBuilder)
    {
        var post = modelBuilder.Entity<NewsPostEntity>();
        post.ToTable("news_posts");
        post.HasKey(row => row.Id);
        post.Property(row => row.Id).HasColumnName("id");
        post.Property(row => row.PublishedAt).HasColumnName("published_at");
        post.Property(row => row.Title).HasColumnName("title").IsRequired();
        post.Property(row => row.Text).HasColumnName("text").IsRequired();
        post.Property(row => row.ImageFile).HasColumnName("image_file");
    }
}
