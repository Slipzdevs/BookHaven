using System.ComponentModel.DataAnnotations;
using BookHaven.Api.Data;
using BookHaven.Api.Dtos;
using BookHaven.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace BookHaven.Api.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController(AppDbContext database) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<BookResponse>>> List(
        [FromQuery] string? search,
        [FromQuery] bool lowStock = false,
        [FromQuery, Range(1, 100_000)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Book> query = database.Books.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(book =>
                book.Title.Contains(term) ||
                book.Author.Contains(term) ||
                book.Isbn.Contains(term));
        }

        if (lowStock)
        {
            query = query.Where(book => book.QuantityOnHand <= book.ReorderLevel);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        IOrderedQueryable<Book> ordered = lowStock
            ? query.OrderBy(book => book.QuantityOnHand).ThenBy(book => book.Title).ThenBy(book => book.Id)
            : query.OrderBy(book => book.Title).ThenBy(book => book.Id);

        var books = await ordered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var items = books.Select(BookResponse.From).ToList();
        return Ok(new PagedResult<BookResponse>(items, page, pageSize, totalCount));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var book = await database.Books
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

        if (book is null)
        {
            return NotFound();
        }

        return Ok(BookResponse.From(book));
    }

    [HttpPost]
    public async Task<ActionResult<BookResponse>> Create(
        CreateBookRequest request,
        CancellationToken cancellationToken)
    {
        var isbn = NormalizeIsbn(request.Isbn);

        if (await database.Books.AnyAsync(b => b.Isbn == isbn, cancellationToken))
        {
            return DuplicateIsbn(isbn);
        }

        var book = new Book
        {
            Isbn = isbn,
            Title = request.Title.Trim(),
            Author = request.Author.Trim(),
            Price = request.Price!.Value,
            QuantityOnHand = request.QuantityOnHand!.Value,
            ReorderLevel = request.ReorderLevel!.Value,
        };

        database.Books.Add(book);

        try
        {
            await database.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsDuplicateKey(exception))
        {
            return DuplicateIsbn(isbn);
        }

        return CreatedAtAction(nameof(GetById), new { id = book.Id }, BookResponse.From(book));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<BookResponse>> Update(
        int id,
        UpdateBookRequest request,
        CancellationToken cancellationToken)
    {
        var book = await database.Books.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
        if (book is null)
        {
            return NotFound();
        }

        var isbn = NormalizeIsbn(request.Isbn);
        if (await database.Books.AnyAsync(b => b.Isbn == isbn && b.Id != id, cancellationToken))
        {
            return DuplicateIsbn(isbn);
        }

        if (book.Version != request.Version!.Value)
        {
            return VersionConflict();
        }

        book.Isbn = isbn;
        book.Title = request.Title.Trim();
        book.Author = request.Author.Trim();
        book.Price = request.Price!.Value;
        book.ReorderLevel = request.ReorderLevel!.Value;
        book.Version += 1;

        try
        {
            await database.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return VersionConflict();
        }
        catch (DbUpdateException exception) when (IsDuplicateKey(exception))
        {
            return DuplicateIsbn(isbn);
        }

        return Ok(BookResponse.From(book));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await database.Books
            .Where(book => book.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        if (deleted == 0)
        {
            return NotFound();
        }

        return NoContent();
    }

    private static string NormalizeIsbn(string isbn) => isbn.Trim().ToUpperInvariant();

    private ObjectResult DuplicateIsbn(string isbn) =>
        Problem(
            title: "Duplicate ISBN",
            detail: $"A book with ISBN {isbn} already exists.",
            statusCode: StatusCodes.Status409Conflict);

    private ObjectResult VersionConflict() =>
        Problem(
            title: "Version conflict",
            detail: "This book was changed by someone else. Reload it and try again.",
            statusCode: StatusCodes.Status409Conflict);

    private static bool IsDuplicateKey(DbUpdateException exception) =>
        exception.InnerException is MySqlException { ErrorCode: MySqlErrorCode.DuplicateKeyEntry };
}
