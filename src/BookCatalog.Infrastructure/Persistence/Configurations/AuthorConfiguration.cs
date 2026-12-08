using BookCatalog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookCatalog.Infrastructure.Persistence.Configurations;

internal sealed class AuthorConfiguration : IEntityTypeConfiguration<Author>
{
    public void Configure(EntityTypeBuilder<Author> builder)
    {

        builder.ToTable("Authors", t =>
        {
            t.HasCheckConstraint("CK_Author_Name_Min2Chars", "LEN([Name]) >= 2");
        });
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Name).HasMaxLength(200);
    }
}