using System.Net;
using System.Net.Http.Json;
using BookHaven.Api.Dtos;
using Xunit;

namespace BookHaven.Api.Tests;

[Collection("Database")]
public class BooksLowStockTests
{
    private readonly HttpClient _client;

    public BooksLowStockTests(ApiFactory factory)
    {
        factory.ResetBooks();
        _client = factory.CreateClient();
    }

    private async Task AddBookAsync(string isbn, string title, int quantity, int reorderLevel)
    {
        var response = await _client.PostAsJsonAsync("/api/books", new CreateBookRequest
        {
            Isbn = isbn,
            Title = title,
            Author = "Test Author",
            Price = 10m,
            QuantityOnHand = quantity,
            ReorderLevel = reorderLevel,
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    private async Task SeedAsync()
    {
        await AddBookAsync("978-0-306-40615-7", "Zero Stock", 0, 8);
        await AddBookAsync("978-3-16-148410-0", "At The Limit", 10, 10);
        await AddBookAsync("978-1-86197-876-9", "Plenty Left", 11, 10);
        await AddBookAsync("0-8044-2957-X", "Running Low", 4, 12);
    }

    [Fact]
    public async Task List_LowStockOnly_ReturnsBooksAtOrBelowReorderLevel_MostUrgentFirst()
    {
        await SeedAsync();

        var result = await _client.GetFromJsonAsync<PagedResult<BookResponse>>("/api/books?lowStock=true");

        Assert.Equal(3, result!.TotalCount);
        Assert.Equal(
            new[] { "Zero Stock", "Running Low", "At The Limit" },
            result.Items.Select(book => book.Title));
        Assert.All(result.Items, book => Assert.True(book.IsLowStock));
    }

    [Fact]
    public async Task List_WithoutLowStockFilter_ReturnsAllBooks()
    {
        await SeedAsync();

        var result = await _client.GetFromJsonAsync<PagedResult<BookResponse>>("/api/books");

        Assert.Equal(4, result!.TotalCount);
    }

    [Fact]
    public async Task List_LowStockWithSearch_AppliesBothFilters()
    {
        await SeedAsync();

        var running = await _client.GetFromJsonAsync<PagedResult<BookResponse>>(
            "/api/books?lowStock=true&search=Running");
        var plenty = await _client.GetFromJsonAsync<PagedResult<BookResponse>>(
            "/api/books?lowStock=true&search=Plenty");

        Assert.Equal("Running Low", Assert.Single(running!.Items).Title);
        Assert.Equal(0, plenty!.TotalCount);
    }

    [Fact]
    public async Task List_InvalidLowStockValue_ReturnsBadRequest()
    {
        var response = await _client.GetAsync("/api/books?lowStock=maybe");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
