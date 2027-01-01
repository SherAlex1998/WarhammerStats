using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ImageMagick;
using WarhammerStats.Api.Controllers.Requests.News;
using WarhammerStats.Api.Controllers.Responses;
using WarhammerStats.Api.Controllers.Responses.News;
using Xunit;

namespace WarhammerStats.Api.Tests;

public sealed class NewsTests
{
    private readonly ApiFixture _api;

    public NewsTests(ApiFixture api)
    {
        _api = api;
    }

    [Fact]
    public async Task Only_an_admin_changes_news()
    {
        var admin = await _api.CreateAdminAsync();
        var post = await AddAsync(admin, "Чужая новость");
        var guest = _api.CreateVisitor();
        var user = _api.CreateVisitor();
        await user.CreatePlayerAsync();

        foreach (var (visitor, expected) in new[] { (guest, HttpStatusCode.Unauthorized), (user, HttpStatusCode.Forbidden) })
        {
            await PostAsync(visitor, "Взлом").AssertRefusedAsync(expected);
            await UpdateAsync(visitor, post.Id, "Взлом").AssertRefusedAsync(expected);
            await SendImageAsync(visitor, post.Id, CreatePicture()).AssertRefusedAsync(expected);
            await visitor.DeleteAsync($"/api/news/{post.Id}/image").AssertRefusedAsync(expected);
            await visitor.DeleteAsync($"/api/news/{post.Id}").AssertRefusedAsync(expected);
        }
        Assert.Contains(await GetAllAsync(guest), item => item.Id == post.Id && item.Title == "Чужая новость");
    }

    [Fact]
    public async Task Newest_post_comes_first_and_a_page_past_the_end_shows_the_last_one()
    {
        var admin = await _api.CreateAdminAsync();
        var guest = _api.CreateVisitor();
        var older = await AddAsync(admin, "Старая");
        var newer = await AddAsync(admin, "Новая");

        var posts = await GetAllAsync(guest);
        Assert.True(posts.FindIndex(item => item.Id == newer.Id) < posts.FindIndex(item => item.Id == older.Id));

        var lastPage = await GetPageAsync(guest, 90_000, 1);
        Assert.Equal(lastPage.TotalPages, lastPage.Page);
        Assert.Single(lastPage.Items);
    }

    [Fact]
    public async Task Admin_edits_and_deletes_a_post()
    {
        var admin = await _api.CreateAdminAsync();
        var post = await AddAsync(admin, "С ошибкой");

        await UpdateAsync(admin, post.Id, "Без ошибки").AssertDoneAsync();
        var edited = (await GetAllAsync(admin)).Single(item => item.Id == post.Id);
        Assert.Equal("Без ошибки", edited.Title);
        Assert.Equal(post.PublishedAt, edited.PublishedAt, TimeSpan.FromMilliseconds(1));

        await admin.DeleteAsync($"/api/news/{post.Id}").AssertDoneAsync();
        Assert.DoesNotContain(await GetAllAsync(admin), item => item.Id == post.Id);
        await admin.DeleteAsync($"/api/news/{post.Id}").AssertRefusedAsync(HttpStatusCode.NotFound, "PostNotFound");
        await UpdateAsync(admin, post.Id, "Снова").AssertRefusedAsync(HttpStatusCode.NotFound, "PostNotFound");
        await SendImageAsync(admin, post.Id, CreatePicture()).AssertRefusedAsync(HttpStatusCode.NotFound, "PostNotFound");
    }

    [Fact]
    public async Task Empty_and_long_posts_are_refused()
    {
        var admin = await _api.CreateAdminAsync();

        await PostAsync(admin, "  ").AssertRefusedAsync(HttpStatusCode.BadRequest);
        await PostAsync(admin, new string('я', 101)).AssertRefusedAsync(HttpStatusCode.BadRequest);
        await PostAsync(admin, "Без текста", "").AssertRefusedAsync(HttpStatusCode.BadRequest);
        await PostAsync(admin, "Длинная", new string('я', 5001)).AssertRefusedAsync(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Picture_is_shrunk_replaced_and_removed_with_the_post()
    {
        var admin = await _api.CreateAdminAsync();
        var guest = _api.CreateVisitor();
        var post = await AddAsync(admin, "С картинкой");

        await SendImageAsync(admin, post.Id, CreatePicture()).AssertDoneAsync();
        var firstUrl = await FindImageUrlAsync(guest, post.Id);
        using (var image = new MagickImage(await guest.GetByteArrayAsync(firstUrl)))
        {
            Assert.Equal((MagickFormat.WebP, 960u, 640u), (image.Format, image.Width, image.Height));
        }

        await SendImageAsync(admin, post.Id, CreatePicture()).AssertDoneAsync();
        var secondUrl = await FindImageUrlAsync(guest, post.Id);
        await guest.GetAsync(firstUrl).AssertRefusedAsync(HttpStatusCode.NotFound);

        await admin.DeleteAsync($"/api/news/{post.Id}/image").AssertDoneAsync();
        Assert.Null(await FindImageUrlAsync(guest, post.Id));
        await guest.GetAsync(secondUrl).AssertRefusedAsync(HttpStatusCode.NotFound);
        await admin.DeleteAsync($"/api/news/{post.Id}/image").AssertDoneAsync();

        await SendImageAsync(admin, post.Id, CreatePicture()).AssertDoneAsync();
        var thirdUrl = await FindImageUrlAsync(guest, post.Id);
        await SendImageAsync(admin, post.Id, [1, 2, 3]).AssertRefusedAsync(HttpStatusCode.BadRequest, "ImageIsWrong");
        Assert.Equal(thirdUrl, await FindImageUrlAsync(guest, post.Id));
        await admin.DeleteAsync($"/api/news/{post.Id}").AssertDoneAsync();
        await guest.GetAsync(thirdUrl).AssertRefusedAsync(HttpStatusCode.NotFound);
    }

    private static byte[] CreatePicture()
    {
        using var image = new MagickImage(MagickColors.Green, 1200, 1200);
        return image.ToByteArray(MagickFormat.Png);
    }

    private static async Task<HttpResponseMessage> PostAsync(HttpClient visitor, string title, string text = "Текст новости")
    {
        return await visitor.PostAsJsonAsync("/api/news", new NewsPostRequest { Title = title, Text = text }, ApiClient.Json);
    }

    private static async Task<NewsPostResponse> AddAsync(HttpClient admin, string title)
    {
        using var response = await PostAsync(admin, title);
        return await response.ReadAsync<NewsPostResponse>();
    }

    private static async Task<HttpResponseMessage> UpdateAsync(HttpClient visitor, long postId, string title)
    {
        var request = new NewsPostRequest { Title = title, Text = "Новый текст" };
        return await visitor.PutAsJsonAsync($"/api/news/{postId}", request, ApiClient.Json);
    }

    private static async Task<HttpResponseMessage> SendImageAsync(HttpClient visitor, long postId, byte[] file)
    {
        var content = new ByteArrayContent(file);
        content.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        using var form = new MultipartFormDataContent { { content, "image", "picture.png" } };
        return await visitor.PutAsync($"/api/news/{postId}/image", form);
    }

    private static async Task<PaginatedResponse<NewsPostResponse>> GetPageAsync(HttpClient visitor, int page, int pageSize)
    {
        using var response = await visitor.GetAsync($"/api/news?page={page}&pageSize={pageSize}");
        return await response.ReadAsync<PaginatedResponse<NewsPostResponse>>();
    }

    private static async Task<List<NewsPostResponse>> GetAllAsync(HttpClient visitor)
    {
        return (await GetPageAsync(visitor, 1, 100)).Items;
    }

    private static async Task<string?> FindImageUrlAsync(HttpClient visitor, long postId)
    {
        return (await GetAllAsync(visitor)).Single(item => item.Id == postId).ImageUrl;
    }
}
