using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using SmartNotesAPI.DTOs.Auth;
using SmartNotesAPI.DTOs.Notes;
using Xunit;

namespace SmartNotesAPI.Tests;

public class NotesApiTests : IClassFixture<SmartNotesApiFactory>
{
    private readonly SmartNotesApiFactory _factory;

    public NotesApiTests(SmartNotesApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetNotes_DefaultPaging_ReturnsEmptyPage()
    {
        using var client = _factory.CreateClient();
        var token = await RegisterAndGetTokenAsync(client);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetFromJsonAsync<PagedNotesResponseDto>("/api/notes");

        Assert.NotNull(response);
        Assert.Empty(response!.Items);
        Assert.Equal(0, response.TotalCount);
        Assert.Equal(1, response.Page);
        Assert.Equal(20, response.PageSize);
        Assert.Equal(0, response.TotalPages);
    }

    [Fact]
    public async Task GetNotes_AfterCreatingNotes_ReturnsPaginationMetadata()
    {
        using var client = _factory.CreateClient();
        var token = await RegisterAndGetTokenAsync(client);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        for (var i = 0; i < 3; i++)
        {
            await client.PostAsJsonAsync("/api/notes", new CreateNoteRequestDto
            {
                Title = $"Note {i}",
                Content = $"Body {i}"
            });
        }

        var page1 = await client.GetFromJsonAsync<PagedNotesResponseDto>("/api/notes?page=1&pageSize=2");

        Assert.NotNull(page1);
        Assert.Equal(2, page1!.Items.Count);
        Assert.Equal(3, page1.TotalCount);
        Assert.Equal(1, page1.Page);
        Assert.Equal(2, page1.PageSize);
        Assert.Equal(2, page1.TotalPages);

        var page2 = await client.GetFromJsonAsync<PagedNotesResponseDto>("/api/notes?page=2&pageSize=2");
        Assert.Single(page2!.Items);
        Assert.Equal("Note 0", page2.Items[0].Title);
    }

    [Fact]
    public async Task GetNotes_SearchQuery_FiltersByTitleOrContent()
    {
        using var client = _factory.CreateClient();
        var token = await RegisterAndGetTokenAsync(client);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        await client.PostAsJsonAsync("/api/notes", new CreateNoteRequestDto
        {
            Title = "Alpha unique",
            Content = "no match here"
        });
        await client.PostAsJsonAsync("/api/notes", new CreateNoteRequestDto
        {
            Title = "Other",
            Content = "beta unique phrase"
        });

        var byTitle = await client.GetFromJsonAsync<PagedNotesResponseDto>("/api/notes?q=Alpha%20unique");
        Assert.Single(byTitle!.Items);
        Assert.Equal("Alpha unique", byTitle.Items[0].Title);

        var byContent = await client.GetFromJsonAsync<PagedNotesResponseDto>("/api/notes?q=beta%20unique");
        Assert.Single(byContent!.Items);
        Assert.Contains("beta unique", byContent.Items[0].Content);
    }

    [Fact]
    public async Task GetNotes_InvalidPage_Returns400()
    {
        using var client = _factory.CreateClient();
        var token = await RegisterAndGetTokenAsync(client);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetAsync("/api/notes?page=0");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetNotes_InvalidPageSize_Returns400()
    {
        using var client = _factory.CreateClient();
        var token = await RegisterAndGetTokenAsync(client);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetAsync("/api/notes?pageSize=101");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetNotes_SortTitleAsc_OrdersCorrectly()
    {
        using var client = _factory.CreateClient();
        var token = await RegisterAndGetTokenAsync(client);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        await client.PostAsJsonAsync("/api/notes", new CreateNoteRequestDto { Title = "Zebra", Content = "x" });
        await client.PostAsJsonAsync("/api/notes", new CreateNoteRequestDto { Title = "Apple", Content = "y" });

        var sorted = await client.GetFromJsonAsync<PagedNotesResponseDto>("/api/notes?sort=title_asc&pageSize=10");

        Assert.Equal(2, sorted!.Items.Count);
        Assert.Equal("Apple", sorted.Items[0].Title);
        Assert.Equal("Zebra", sorted.Items[1].Title);
    }

    private static async Task<string> RegisterAndGetTokenAsync(HttpClient client)
    {
        client.DefaultRequestHeaders.Authorization = null;

        var email = $"user_{Guid.NewGuid():N}@test.local";
        var register = await client.PostAsJsonAsync("/api/auth/register", new RegisterRequestDto
        {
            Email = email,
            Password = "SecurePass123!"
        });
        register.EnsureSuccessStatusCode();
        var auth = await register.Content.ReadFromJsonAsync<AuthResponseDto>();
        Assert.NotNull(auth?.Token);
        return auth.Token;
    }
}
