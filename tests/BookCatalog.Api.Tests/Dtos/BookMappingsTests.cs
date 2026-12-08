using BookCatalog.Api.Dtos;
using BookCatalog.Domain.Entities;

namespace BookCatalog.Api.Tests.Dtos;

public class BookMappingsTests
{
    [Fact]
    public void ToResponse_ReturnsAuthorsInPositionOrder()
    {
        var book = new Book
        {
            Id = 7,
            Title = "Good Omens",
            Year = 1990,
            BookAuthors =
            [
                new BookAuthor { AuthorId = 2, Position = 2, Author = new Author { Id = 2, Name = "Neil Gaiman" } },
                new BookAuthor { AuthorId = 1, Position = 1, Author = new Author { Id = 1, Name = "Terry Pratchett" } },
            ]
        };

        var result = book.ToResponse();

        Assert.Equal(7, result.Id);
        Assert.Equal("Good Omens", result.Title);
        Assert.Equal(1990, result.Year);
        Assert.Equal(new[] { "Terry Pratchett", "Neil Gaiman" }, result.Authors.Select(a => a.Name));
    }

    [Fact]
    public void ToEntity_WithId_UsesGivenIdAndMapsAuthorOrderToPosition()
    {
        var bookRequest = new BookRequest { Title = "Dune", AuthorIds = [7, 3], Year = 1965 };

        var result = bookRequest.ToEntity(5);

        Assert.Equal(5, result.Id);
        Assert.Equal("Dune", result.Title);
        Assert.Equal(1965, result.Year);

        Assert.Equal(2, result.BookAuthors.Count);
        Assert.Equal(7, result.BookAuthors[0].AuthorId);
        Assert.Equal(1, result.BookAuthors[0].Position);
        Assert.Equal(3, result.BookAuthors[1].AuthorId);
        Assert.Equal(2, result.BookAuthors[1].Position);
    }

    [Fact]
    public void ToEntity_WithoutId_LeavesIdZero()
    {
        var bookRequest = new BookRequest { Title = "Dune", Year = 1965 };

        var result = bookRequest.ToEntity();

        Assert.Equal(0, result.Id);
    }
}