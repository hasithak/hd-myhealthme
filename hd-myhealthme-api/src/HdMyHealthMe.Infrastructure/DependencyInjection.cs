using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using HdMyHealthMe.Application.Common.Interfaces;
using HdMyHealthMe.Domain.Entities;
using HdMyHealthMe.Infrastructure.Identity;
using HdMyHealthMe.Infrastructure.Persistence;
using HdMyHealthMe.Infrastructure.Persistence.Interceptors;
using HdMyHealthMe.Infrastructure.Services;
using HdMyHealthMe.Infrastructure.Services.Gemini;

namespace HdMyHealthMe.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<AuditableEntitySaveChangesInterceptor>();

        // Configure connection string (defaulting to a local SQLite db file)
        var connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? "Data Source=HdMyHealthMe.db";

        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.UseSqlite(connectionString);
        });

        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

        // Configure ASP.NET Core Identity
        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = 6;
            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        // Bind JwtSettings section
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));

        // Bind GeminiSettings section
        services.Configure<GeminiSettings>(configuration.GetSection(GeminiSettings.SectionName));

        // Register Identity Service & Current User Service
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddTransient<IIdentityService, IdentityService>();
        services.AddTransient<IDateTime, DateTimeService>();

        // Register Gemini AI Lab Report Parser Service
        services.AddHttpClient<ILabReportParserService, GeminiLabReportParserService>();

        return services;
    }
}
