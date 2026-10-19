using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using BookHaven.Api.Data;
using BookHaven.Api.Dtos;
using BookHaven.Api.Models;
using Microsoft.Extensions.DependencyInjection;

namespace BookHaven.Api.Tests;

[Collection("Database")]
public class BooksUpdateDeleteTests
{
    private readonly ApiFactory _factory;
    private readonly HttpClient _client;

    public BooksUpdateDeleteTests(ApiFactory factory)
    {
        _factory = factory;
        factory.ResetBooks();
        _client = factory.CreateClient();
    }

    private static CreateBookRequest NewBook(
        string isbn = "978-0-306-40615-7",
        string title = "Tales of the Mekong",
        int quantity = 10) => new()
    {
        Isbn = isbn,
        Title = title,
        Author = "Dara Vong",
        Price = 12.5m,
        QuantityOnHand = quantity,
        ReorderLevel = 5,
    };

    private async Task<BookResponse> CreateAsync(CreateBookRequest request)
    {
        var response = await _client.PostAsJsonAsync("/api/books", request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var book = await response.Content.ReadFromJsonAsync<BookResponse>();
        Assert.NotNull(book);
        return book;
    }

    private static object UpdateBody(
        BookResponse book,
        string? isbn = null,
        string? title = null,
        decimal price = 15m,
        int? version = null) => new
    {
        isbn = isbn ?? book.Isbn,
        title = title ?? book.Title,
        author = book.Author,
        price,
        reorderLevel = book.ReorderLevel,
        version = version ?? book.Version,
    };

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

    [Fact]
    public async Task Update_ValidRequest_UpdatesFieldsAndIncrementsVersion()
    {
        var created = await CreateAsync(NewBook());
        Assert.Equal(1, created.Version);

        var response = await _client.PutAsJsonAsync(
            $"/api/books/{created.Id}",
            UpdateBody(created, title: "  New Title  ", price: 20m));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<BookResponse>();
        Assert.NotNull(updated);
        Assert.Equal("New Title", updated.Title);
        Assert.Equal(20m, updated.Price);
        Assert.Equal(2, updated.Version);
    }

    [Fact]
    public async Task Update_DoesNotChangeQuantityOnHand_EvenIfClientSendsIt()
    {
        var created = await CreateAsync(NewBook(quantity: 10));

        var response = await _client.PutAsJsonAsync($"/api/books/{created.Id}", new
        {
            isbn = created.Isbn,
            title = created.Title,
            author = created.Author,
            price = 15m,
            reorderLevel = created.ReorderLevel,
            version = created.Version,
            quantityOnHand = 999,
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var fetched = await _client.GetFromJsonAsync<BookResponse>($"/api/books/{created.Id}");
        Assert.Equal(10, fetched!.QuantityOnHand);
    }

    [Fact]
    public async Task Update_UnknownId_ReturnsNotFound()
    {
        var response = await _client.PutAsJsonAsync("/api/books/999999", new
        {
            isbn = "978-0-306-40615-7",
            title = "Anything",
            author = "Anyone",
            price = 10m,
            reorderLevel = 1,
            version = 1,
        });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_StaleVersion_ReturnsConflict()
    {
        var created = await CreateAsync(NewBook());

        var first = await _client.PutAsJsonAsync(
            $"/api/books/{created.Id}", UpdateBody(created, title: "First editor"));
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);

        var second = await _client.PutAsJsonAsync(
            $"/api/books/{created.Id}", UpdateBody(created, title: "Second editor"));

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);

        var fetched = await _client.GetFromJsonAsync<BookResponse>($"/api/books/{created.Id}");
        Assert.Equal("First editor", fetched!.Title);
    }

    [Fact]
    public async Task Update_IsbnOfAnotherBook_ReturnsConflict()
    {
        await CreateAsync(NewBook(isbn: "978-0-306-40615-7"));
        var second = await CreateAsync(NewBook(
            isbn: "978-3-16-148410-0", title: "The Silent River"));

        var response = await _client.PutAsJsonAsync(
            $"/api/books/{second.Id}", UpdateBody(second, isbn: "978-0-306-40615-7"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Update_KeepingOwnIsbn_Succeeds()
    {
        var created = await CreateAsync(NewBook());

        var response = await _client.PutAsJsonAsync(
            $"/api/books/{created.Id}", UpdateBody(created, title: "Same ISBN, new title"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Update_InvalidPrice_ReturnsBadRequest()
    {
        var created = await CreateAsync(NewBook());

        var response = await _client.PutAsJsonAsync(
            $"/api/books/{created.Id}", UpdateBody(created, price: -5m));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(await ErrorFieldsAsync(response),
            field => field.Equals("Price", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Update_MissingVersion_ReturnsBadRequest()
    {
        var created = await CreateAsync(NewBook());

        var response = await _client.PutAsJsonAsync($"/api/books/{created.Id}", new
        {
            isbn = created.Isbn,
            title = created.Title,
            author = created.Author,
            price = 15m,
            reorderLevel = created.ReorderLevel,
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(await ErrorFieldsAsync(response),
            field => field.Equals("Version", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Delete_ExistingBook_ReturnsNoContentAndBookIsGone()
    {
        var created = await CreateAsync(NewBook());

        var deleteResponse = await _client.DeleteAsync($"/api/books/{created.Id}");
        var getResponse = await _client.GetAsync($"/api/books/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_UnknownId_ReturnsNotFound()
    {
        var response = await _client.DeleteAsync("/api/books/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public void Book_Version_IsConfiguredAsConcurrencyToken()
    {
        using var scope = _factory.Services.CreateScope();
        var database = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var version = database.Model.FindEntityType(typeof(Book))!
            .FindProperty(nameof(Book.Version))!;

        Assert.True(version.IsConcurrencyToken);
    }
}
