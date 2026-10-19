using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using BookHaven.Api.Dtos;

namespace BookHaven.Api.Tests;

[CollectionDefinition("Database")]
public class DatabaseCollection : ICollectionFixture<ApiFactory>
{
}

[Collection("Database")]
public class BooksApiTests
{
    private readonly HttpClient _client;

    public BooksApiTests(ApiFactory factory)
    {
        factory.ResetBooks();
        _client = factory.CreateClient();
    }

    private static CreateBookRequest NewBook(
        string isbn = "978-0-306-40615-7",
        string title = "Tales of the Mekong",
        string author = "Dara Vong",
        decimal price = 12.5m,
        int quantity = 10,
        int reorderLevel = 5) => new()
    {
        Isbn = isbn,
        Title = title,
        Author = author,
        Price = price,
        QuantityOnHand = quantity,
        ReorderLevel = reorderLevel,
    };

    private async Task<BookResponse> CreateAsync(CreateBookRequest request)
    {
        var response = await _client.PostAsJsonAsync("/api/books", request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var book = await response.Content.ReadFromJsonAsync<BookResponse>();
        Assert.NotNull(book);
        return book;
    }

    private static async Task<List<string>> ErrorFieldsAsync(HttpResponseMessage response)
    {
        var json = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(json);
        return document.RootElement
            .GetProperty("errors")
            .EnumerateObject()
            .Select(property => property.Name)
            .ToList();
    }

    private async Task SeedThreeBooksAsync()
    {
        await CreateAsync(NewBook(
            "978-0-306-40615-7", "Tales of the Mekong", "Dara Vong",
            quantity: 2, reorderLevel: 10));
        await CreateAsync(NewBook(
            "978-3-16-148410-0", "The Silent River", "Maly Keo",
            quantity: 20, reorderLevel: 10));
        await CreateAsync(NewBook(
            "978-1-86197-876-9", "Basic Khmer Grammar", "Vannak Ros",
            quantity: 4, reorderLevel: 12));
    }

    [Fact]
    public async Task Create_ValidBook_ReturnsCreatedWithLocationAndCleanedValues()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/books",
            NewBook(isbn: "0-8044-2957-x", title: "  Tales of the Mekong  ", price: 12.5m));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var book = await response.Content.ReadFromJsonAsync<BookResponse>();
        Assert.NotNull(book);
        Assert.True(book.Id > 0);
        Assert.Equal("0-8044-2957-X", book.Isbn);
        Assert.Equal("Tales of the Mekong", book.Title);
        Assert.Equal(12.5m, book.Price);
    }

    [Theory]
    [InlineData("-1")]
    [InlineData("10.999")]
    [InlineData("100000000")]
    public async Task Create_InvalidPrice_ReturnsBadRequest(string price)
    {
        var request = NewBook(price: decimal.Parse(price, CultureInfo.InvariantCulture));

        var response = await _client.PostAsJsonAsync("/api/books", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(await ErrorFieldsAsync(response),
            field => field.Equals("Price", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Create_MissingPrice_ReturnsBadRequest()
    {
        var response = await _client.PostAsJsonAsync("/api/books", new
        {
            isbn = "978-0-306-40615-7",
            title = "Test",
            author = "Test",
            quantityOnHand = 1,
            reorderLevel = 1,
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(await ErrorFieldsAsync(response),
            field => field.Equals("Price", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Create_NegativeQuantity_ReturnsBadRequest()
    {
        var response = await _client.PostAsJsonAsync("/api/books", NewBook(quantity: -1));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(await ErrorFieldsAsync(response),
            field => field.Equals("QuantityOnHand", StringComparison.OrdinalIgnoreCase));
    }

    [Theory]
    [InlineData("0-8044-2957-X")]
    [InlineData("0-8044-2957-x")]
    public async Task Create_DuplicateIsbn_ReturnsConflict(string secondIsbn)
    {
        await CreateAsync(NewBook(isbn: "0-8044-2957-X"));

        var response = await _client.PostAsJsonAsync(
            "/api/books", NewBook(isbn: secondIsbn, title: "Another Title"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task GetById_ExistingBook_ReturnsIt()
    {
        var created = await CreateAsync(NewBook());

        var response = await _client.GetAsync($"/api/books/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var book = await response.Content.ReadFromJsonAsync<BookResponse>();
        Assert.Equal(created, book);
    }

    [Fact]
    public async Task GetById_UnknownId_ReturnsNotFoundProblem()
    {
        var response = await _client.GetAsync("/api/books/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task List_Search_FindsByTitleAuthorOrIsbn_IgnoringCase()
    {
        await SeedThreeBooksAsync();

        var byTitle = await _client.GetFromJsonAsync<PagedResult<BookResponse>>(
            "/api/books?search=SILENT");
        var byAuthor = await _client.GetFromJsonAsync<PagedResult<BookResponse>>(
            "/api/books?search=vannak");
        var byIsbn = await _client.GetFromJsonAsync<PagedResult<BookResponse>>(
            "/api/books?search=148410");

        Assert.Equal("The Silent River", Assert.Single(byTitle!.Items).Title);
        Assert.Equal("Basic Khmer Grammar", Assert.Single(byAuthor!.Items).Title);
        Assert.Equal("The Silent River", Assert.Single(byIsbn!.Items).Title);
    }

    [Fact]
    public async Task List_Paging_ReturnsSortedPagesAndTotalCount()
    {
        await SeedThreeBooksAsync();

        var first = await _client.GetFromJsonAsync<PagedResult<BookResponse>>(
            "/api/books?page=1&pageSize=2");
        var second = await _client.GetFromJsonAsync<PagedResult<BookResponse>>(
            "/api/books?page=2&pageSize=2");

        Assert.Equal(3, first!.TotalCount);
        Assert.Equal(
            new[] { "Basic Khmer Grammar", "Tales of the Mekong" },
            first.Items.Select(book => book.Title));
        Assert.Equal(new[] { "The Silent River" }, second!.Items.Select(book => book.Title));
    }

    [Fact]
    public async Task List_FlagsLowStockBooks()
    {
        await SeedThreeBooksAsync();

        var all = await _client.GetFromJsonAsync<PagedResult<BookResponse>>("/api/books");
        var byTitle = all!.Items.ToDictionary(book => book.Title);

        Assert.True(byTitle["Tales of the Mekong"].IsLowStock);
        Assert.True(byTitle["Basic Khmer Grammar"].IsLowStock);
        Assert.False(byTitle["The Silent River"].IsLowStock);
    }

    [Theory]
    [InlineData("page=0")]
    [InlineData("pageSize=0")]
    [InlineData("pageSize=101")]
    public async Task List_InvalidPaging_ReturnsBadRequest(string query)
    {
        var response = await _client.GetAsync($"/api/books?{query}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
