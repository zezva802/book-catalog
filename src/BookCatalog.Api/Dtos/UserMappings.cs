using BookCatalog.Domain.Entities;

namespace BookCatalog.Api.Dtos;
public static class UserMappings
{
    public static User ToEntity(this UserRequest request) => new User
    {
        Name=request.Name,
        Email=request.Email
    };

    public static UserResponse ToResponse(this User user) =>
        new(user.Id,user.Name,user.Email);
}