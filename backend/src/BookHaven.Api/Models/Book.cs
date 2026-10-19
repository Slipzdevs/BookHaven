namespace BookHaven.Api.Models;

public class Book
{
    public int Id { get; set; }

    /// <summary>ISBN, up to 17 characters (ISBN-13 with hyphens).</summary>
    public string Isbn { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Author { get; set; } = string.Empty;

    /// <summary>Selling price in the store's currency. Stored as decimal(10,2).</summary>
    public decimal Price { get; set; }

    public int QuantityOnHand { get; set; }

    /// <summary>Reorder when QuantityOnHand falls to or below this number.</summary>
    public int ReorderLevel { get; set; }

    /// <summary>
    /// Goes up by 1 on every update. Used to detect two people editing the same book at once.
    /// </summary>
    public int Version { get; set; } = 1;
}
