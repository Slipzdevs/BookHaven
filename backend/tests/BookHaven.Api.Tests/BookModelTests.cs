using BookHaven.Api.Data;
using BookHaven.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

namespace BookHaven.Api.Tests;

public class BookModelTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseMySql(
                "Server=127.0.0.1;Port=1;Database=unused",
                new MySqlServerVersion(new Version(8, 4, 0)))
            .Options;

        return new AppDbContext(options);
    }

    private static Microsoft.EntityFrameworkCore.Metadata.IEntityType BookType(AppDbContext context)
    {
        return context.Model.FindEntityType(typeof(Book))!;
    }

    [Fact]
    public void Price_IsDecimalWithPrecision10AndScale2()
    {
        using var context = CreateContext();
        var price = BookType(context).FindProperty(nameof(Book.Price))!;

        Assert.Equal(10, price.GetPrecision());
        Assert.Equal(2, price.GetScale());
    }

    [Fact]
    public void Isbn_IsRequired_Max17Characters_AndUnique()
    {
        using var context = CreateContext();
        var type = BookType(context);
        var isbn = type.FindProperty(nameof(Book.Isbn))!;

        Assert.False(isbn.IsNullable);
        Assert.Equal(17, isbn.GetMaxLength());
        Assert.Contains(type.GetIndexes(), index =>
            index.IsUnique && index.Properties.Count == 1 && index.Properties[0].Name == nameof(Book.Isbn));
    }

    [Theory]
    [InlineData(nameof(Book.Title))]
    [InlineData(nameof(Book.Author))]
    public void TitleAndAuthor_AreRequired_Max200Characters(string propertyName)
    {
        using var context = CreateContext();
        var property = BookType(context).FindProperty(propertyName)!;

        Assert.False(property.IsNullable);
        Assert.Equal(200, property.GetMaxLength());
    }

    [Fact]
    public void Book_HasThreeNonNegativeCheckConstraints()
    {
        using var context = CreateContext();
        var model = context.GetService<IDesignTimeModel>().Model;
        var names = model.FindEntityType(typeof(Book))!
            .GetCheckConstraints()
            .Select(check => check.Name)
            .ToList();

        Assert.Contains("CK_Books_Price_NonNegative", names);
        Assert.Contains("CK_Books_QuantityOnHand_NonNegative", names);
        Assert.Contains("CK_Books_ReorderLevel_NonNegative", names);
    }
}
