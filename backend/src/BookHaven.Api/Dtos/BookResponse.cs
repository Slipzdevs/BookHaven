using BookHaven.Api.Models;

namespace BookHaven.Api.Dtos;

public sealed record BookResponse(
    int Id,
    string Isbn,
    string Title,
    string Author,
    decimal Price,
    int QuantityOnHand,
    int ReorderLevel,
    bool IsLowStock,
    int Version)
{
    public static BookResponse From(Book book) => new(
        book.Id,
        book.Isbn,
        book.Title,
        book.Author,
        book.Price,
        book.QuantityOnHand,
        book.ReorderLevel,
        book.QuantityOnHand <= book.ReorderLevel,
        book.Version);
}
