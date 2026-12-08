namespace BookCatalog.Domain.Entities;

public class Author
{
    public int Id {get; set;}

    ///<summary>
    /// Name of the author
    /// </summary>
    public required string Name {get; set;}

    public List<BookAuthor> BookAuthors {get; set;} = [];
}