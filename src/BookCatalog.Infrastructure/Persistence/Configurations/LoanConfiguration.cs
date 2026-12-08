using BookCatalog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookCatalog.Infrastructure.Persistence.Configurations;
internal sealed class LoanConfiguration: IEntityTypeConfiguration<Loan>
{
    public void Configure(EntityTypeBuilder<Loan> builder)
    {
        builder.HasKey(l => l.Id);

        builder.HasOne(l => l.Copy).WithMany().HasForeignKey(l => l.CopyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(l => l.User).WithMany().HasForeignKey(l => l.UserId).OnDelete(DeleteBehavior.Restrict);


        builder.HasIndex(l => l.CopyId, "IX_Loans_CopyId");

        builder.HasIndex(l => l.CopyId, "IX_Loans_CopyId_Active")
            .IsUnique()
            .HasFilter("[ReturnedAt] IS NULL");

        builder.ToTable("Loans", t =>
            t.HasCheckConstraint("CK_Loans_ReturnedAfterBorrowed", "[ReturnedAt] IS NULL OR [ReturnedAt] >= [BorrowedAt]"));
    }
}