using System;
using System.Linq;
using System.Threading.Tasks;
using HdMyHealthMe.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace HdMyHealthMe.Infrastructure.Persistence;

public class ApplicationDbContextSeed
{
    public static async Task SeedSampleDataAsync(ApplicationDbContext context, ILogger logger)
    {
        try
        {
            if (!context.Patients.Any())
            {
                context.Patients.AddRange(
                    new Patient("John", "Doe", new DateTime(1985, 5, 12), "john.doe@example.com", "+15551234567"),
                    new Patient("Jane", "Smith", new DateTime(1990, 8, 24), "jane.smith@example.com", "+15559876543"),
                    new Patient("Alice", "Johnson", new DateTime(1978, 11, 3), "alice.j@example.com", "+15555551234")
                );

                await context.SaveChangesAsync();
                logger.LogInformation("Database seeded with sample patient records.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }
}
