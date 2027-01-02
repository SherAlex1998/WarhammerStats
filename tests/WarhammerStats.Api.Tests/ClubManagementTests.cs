using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ImageMagick;
using WarhammerStats.Api.Controllers.Requests.Club;
using WarhammerStats.Api.Controllers.Responses.Club;
using WarhammerStats.Api.Services;
using WarhammerStats.Database.Games;
using Xunit;

namespace WarhammerStats.Api.Tests;

public sealed class ClubManagementTests
{
    private readonly ApiFixture _api;

    public ClubManagementTests(ApiFixture api)
    {
        _api = api;
    }

    [Fact]
    public async Task Only_an_admin_changes_days_and_tables()
    {
        var guest = _api.CreateVisitor();
        var user = _api.CreateVisitor();
        await user.CreatePlayerAsync();
        var date = ClubCalendar.GetToday().AddDays(200);

        foreach (var (visitor, expected) in new[] { (guest, HttpStatusCode.Unauthorized), (user, HttpStatusCode.Forbidden) })
        {
            await visitor.GetAsync("/api/game-days/all").AssertRefusedAsync(expected);
            await AddDayAsync(visitor, date).AssertRefusedAsync(expected);
            await UpdateDayAsync(visitor, date, OpenDay).AssertRefusedAsync(expected);
            await AddTableAsync(visitor, 60).AssertRefusedAsync(expected);
            await HideTableAsync(visitor, 1, true).AssertRefusedAsync(expected);
            await SendImageAsync(visitor, 1, CreatePicture(MagickFormat.Png), "image/png").AssertRefusedAsync(expected);
        }
    }

    [Fact]
    public async Task Admin_adds_cancels_and_returns_a_day()
    {
        var admin = await _api.CreateAdminAsync();
        var guest = _api.CreateVisitor();
        var date = ClubCalendar.GetToday().AddDays(201);

        await AddDayAsync(admin, date).AssertDoneAsync();
        await AddDayAsync(admin, date).AssertRefusedAsync(HttpStatusCode.Conflict, "DayExists");
        await AddGameAsync(date);
        Assert.Contains(await GetDaysAsync(guest), day => day.Date == date);

        await UpdateDayAsync(admin, date, OpenDay with { IsCancelled = true, Comment = "Ремонт" }).AssertDoneAsync();
        Assert.DoesNotContain(await GetDaysAsync(guest), day => day.Date == date);
        var cancelled = (await GetAllDaysAsync(admin)).Single(item => item.Day.Date == date);
        Assert.Equal("Ремонт", cancelled.Day.Comment);
        Assert.Equal(1, cancelled.GameCount);

        await UpdateDayAsync(admin, date, OpenDay with { Title = "Турнир", IsBookingOpen = false }).AssertDoneAsync();
        var returned = (await GetDaysAsync(guest)).Single(day => day.Date == date);
        Assert.Equal("Турнир", returned.Title);
        Assert.False(returned.IsBookingOpen);
    }

    [Fact]
    public async Task Wrong_days_are_refused()
    {
        var admin = await _api.CreateAdminAsync();
        var today = ClubCalendar.GetToday();

        await AddDayAsync(admin, today.AddDays(-1)).AssertRefusedAsync(HttpStatusCode.Conflict, "DayIsPast");
        await UpdateDayAsync(admin, today.AddDays(202), OpenDay).AssertRefusedAsync(HttpStatusCode.NotFound, "DayNotFound");
        var longTitle = OpenDay with { Title = new string('я', 41) };
        await UpdateDayAsync(admin, today, longTitle).AssertRefusedAsync(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Admin_adds_and_hides_a_table()
    {
        var admin = await _api.CreateAdminAsync();

        await AddTableAsync(admin, 61).AssertDoneAsync();
        await AddTableAsync(admin, 61).AssertRefusedAsync(HttpStatusCode.Conflict, "TableExists");
        await AddTableAsync(admin, 0).AssertRefusedAsync(HttpStatusCode.BadRequest);
        await AddTableAsync(admin, 100).AssertRefusedAsync(HttpStatusCode.BadRequest);
        Assert.Null((await GetTableAsync(61)).ImageUrl);

        await HideTableAsync(admin, 61, true).AssertDoneAsync();
        Assert.True((await GetTableAsync(61)).IsHidden);
        await HideTableAsync(admin, 61, false).AssertDoneAsync();
        Assert.False((await GetTableAsync(61)).IsHidden);
        await HideTableAsync(admin, 98, true).AssertRefusedAsync(HttpStatusCode.NotFound, "TableNotFound");
    }

    [Fact]
    public async Task Picture_is_turned_shrunk_and_replaces_the_old_one()
    {
        var admin = await _api.CreateAdminAsync();
        var guest = _api.CreateVisitor();
        await AddTableAsync(admin, 62).AssertDoneAsync();

        await SendImageAsync(admin, 62, CreatePicture(MagickFormat.Png), "image/png").AssertDoneAsync();
        var firstUrl = (await GetTableAsync(62)).ImageUrl;
        await SendImageAsync(admin, 62, CreatePhoneShot(), "image/jpeg").AssertDoneAsync();
        var secondUrl = (await GetTableAsync(62)).ImageUrl;

        await guest.GetAsync(firstUrl).AssertRefusedAsync(HttpStatusCode.NotFound);
        using var image = new MagickImage(await guest.GetByteArrayAsync(secondUrl));
        Assert.Equal(MagickFormat.WebP, image.Format);
        Assert.Equal((480u, 352u), (image.Width, image.Height));
        Assert.Null(image.GetExifProfile());
        using var pixels = image.GetPixels();
        Assert.True(pixels.GetPixel(240, 20).ToColor()!.R > 200, "The top of the turned photo must be red");
        Assert.True(pixels.GetPixel(240, 330).ToColor()!.B > 200, "The bottom of the turned photo must be blue");
    }

    [Theory]
    [InlineData("image/png", "это не картинка")]
    [InlineData("image/jpeg", "<svg xmlns='http://www.w3.org/2000/svg' width='9' height='9'><rect width='9' height='9'/></svg>")]
    [InlineData("image/svg+xml", "<svg xmlns='http://www.w3.org/2000/svg' width='9' height='9'><rect width='9' height='9'/></svg>")]
    public async Task File_that_is_not_a_picture_is_refused(string contentType, string content)
    {
        var admin = await _api.CreateAdminAsync();
        var before = (await GetTableAsync(8)).ImageUrl;

        var file = System.Text.Encoding.UTF8.GetBytes(content);
        await SendImageAsync(admin, 8, file, contentType).AssertRefusedAsync(HttpStatusCode.BadRequest, "ImageIsWrong");

        Assert.Equal(before, (await GetTableAsync(8)).ImageUrl);
    }

    private static UpdateGameDayRequest OpenDay => new() { IsCancelled = false, IsBookingOpen = true };

    private static byte[] CreatePicture(MagickFormat format)
    {
        using var image = new MagickImage(MagickColors.Green, 1000, 500);
        return image.ToByteArray(format);
    }

    private static byte[] CreatePhoneShot()
    {
        using var image = new MagickImage(MagickColors.Red, 800, 600);
        using var rightHalf = new MagickImage(MagickColors.Blue, 400, 600);
        image.Composite(rightHalf, 400, 0, CompositeOperator.Over);
        var exif = new ExifProfile();
        exif.SetValue(ExifTag.Orientation, (ushort)6);
        image.SetProfile(exif);
        image.Orientation = Orientation.RightTop;
        return image.ToByteArray(MagickFormat.Jpeg);
    }

    private async Task AddGameAsync(DateOnly date)
    {
        await using var db = _api.CreateDatabase();
        db.Games.Add(new GameEntity { GameDate = date, TableNumber = 1, Status = GameStatus.Active, BookedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();
    }

    private static async Task<HttpResponseMessage> AddDayAsync(HttpClient visitor, DateOnly date)
    {
        return await visitor.PostAsJsonAsync("/api/game-days", new AddGameDayRequest { Date = date }, ApiClient.Json);
    }

    private static async Task<HttpResponseMessage> UpdateDayAsync(HttpClient visitor, DateOnly date, UpdateGameDayRequest day)
    {
        return await visitor.PutAsJsonAsync($"/api/game-days/{date:yyyy-MM-dd}", day, ApiClient.Json);
    }

    private static async Task<List<GameDayResponse>> GetDaysAsync(HttpClient visitor)
    {
        using var response = await visitor.GetAsync("/api/game-days");
        return await response.ReadAsync<List<GameDayResponse>>();
    }

    private static async Task<List<AdminGameDayResponse>> GetAllDaysAsync(HttpClient admin)
    {
        using var response = await admin.GetAsync("/api/game-days/all");
        return await response.ReadAsync<List<AdminGameDayResponse>>();
    }

    private static async Task<HttpResponseMessage> AddTableAsync(HttpClient visitor, int number)
    {
        return await visitor.PostAsJsonAsync("/api/tables", new AddTableRequest { Number = number }, ApiClient.Json);
    }

    private static async Task<HttpResponseMessage> HideTableAsync(HttpClient visitor, int number, bool isHidden)
    {
        return await visitor.PutAsJsonAsync($"/api/tables/{number}", new UpdateTableRequest { IsHidden = isHidden }, ApiClient.Json);
    }

    private static async Task<HttpResponseMessage> SendImageAsync(HttpClient visitor, int number, byte[] file, string contentType)
    {
        var content = new ByteArrayContent(file);
        content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        using var form = new MultipartFormDataContent { { content, "image", "picture" } };
        return await visitor.PutAsync($"/api/tables/{number}/image", form);
    }

    private async Task<ClubTableResponse> GetTableAsync(int number)
    {
        using var response = await _api.CreateVisitor().GetAsync("/api/tables");
        var tables = await response.ReadAsync<List<ClubTableResponse>>();
        return tables.Single(table => table.Number == number);
    }
}
