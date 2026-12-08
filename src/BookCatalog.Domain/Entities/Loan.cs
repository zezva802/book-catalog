namespace BookCatalog.Domain.Entities;

public class Loan
{
    public int Id { get; set; }

    public int CopyId { get; set; }
    public Copy Copy { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public DateTimeOffset BorrowedAt { get; set; }

    /// <summary>
    /// Null while the copy is still borrowed.
    /// </summary>
    public DateTimeOffset? ReturnedAt { get; set; }
}