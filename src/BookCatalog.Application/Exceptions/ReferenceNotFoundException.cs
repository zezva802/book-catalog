namespace BookCatalog.Application.Exceptions;

public sealed class ReferenceNotFoundException(string field, int id): Exception($"'{field}' '{id}' does not exist")
{
    public string Field{get;} = field;
    public int Id{get;} = id;
}