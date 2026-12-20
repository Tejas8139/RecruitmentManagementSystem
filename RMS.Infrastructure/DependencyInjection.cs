using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RMS.Application.Interfaces.Repositories;
using RMS.Application.Interfaces.Services;
using RMS.Infrastructure.Identity;
using RMS.Infrastructure.Persistence;
using RMS.Infrastructure.Repositories;

namespace RMS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException(
                "Database connection string is missing.");

        // Configure SQL Server
        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

        // Configure ASP.NET Core Identity
        services.AddIdentityCore<ApplicationUser>(options =>
        {
            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;

            options.User.RequireUniqueEmail = true;

            options.Lockout.DefaultLockoutTimeSpan =  TimeSpan.FromMinutes(15);

            options.Lockout.MaxFailedAccessAttempts = 5;
        })
        .AddRoles<IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>();

        // Register repositories
        services.AddScoped<IJobRepository, JobRepository>();
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<JwtTokenGenerator>();
        return services;
    }
}