using BookCatalog.Application.ReadModels;
using BookCatalog.Domain.Entities;

namespace BookCatalog.Api.Dtos;

public static class CopyMappings
{
    public static CopyResponse ToResponse(this Copy copy) =>
        new(copy.Id, copy.BookId, true);

    public static CopyResponse ToResponse(this CopyStatus copyStatus) =>
        new(copyStatus.Id, copyStatus.BookId, copyStatus.IsAvailable);

}