using BookCatalog.Application.Abstractions;
using BookCatalog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BookCatalog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration
    )
    {
        var connectionString = configuration.GetConnectionString("BookCatalog") ?? throw new InvalidOperationException("Connection string 'BookCatalog' is not configured.");

        services.AddDbContext<BookCatalogDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IBookRepository, EfBookRepository>();
        services.AddScoped<IAuthorRepository, EfAuthorRepository>();
        services.AddScoped<IUserRepository, EfUserRepository>();
        services.AddScoped<ICopyRepository, EfCopyRepository>();
        services.AddScoped<ILoanRepository, EfLoanRepository>();

        return services;
    }
}