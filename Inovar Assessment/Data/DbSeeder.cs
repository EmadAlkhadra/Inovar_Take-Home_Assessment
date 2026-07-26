using Inovar_Assessment.Domain;
using Inovar_Assessment.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Inovar_Assessment.Data;

public static class DbSeeder
{
    public static async Task MigrateAndSeedAsync(AppDbContext db, CancellationToken ct = default)
    {
        await db.Database.MigrateAsync(ct);

        if (await db.Opportunities.AnyAsync(ct))
        {
            return;
        }

        var baseDate = new DateTime(2026, 1, 1, 9, 0, 0, DateTimeKind.Utc);
        var cities = new[] { "Damascus", "Latakia", "Homs", "Aleppo", "Hama" };
        var categories = Enum.GetValues<OpportunityCategory>();
        var statuses = new[]
        {
            OpportunityStatus.Draft,
            OpportunityStatus.Published,
            OpportunityStatus.Published,
            OpportunityStatus.Closed
        };

        var opportunities = new List<Opportunity>();
        for (var i = 0; i < 24; i++)
        {
            var category = categories[i % categories.Length];
            var city = cities[i % cities.Length];

            var opportunity = new Opportunity
            {
                Title = $"{category} space in {city} #{i + 1}",
                City = city,
                Category = category,
                AnnualPrice = 25_000m + i * 5_000m,
                Status = statuses[i % statuses.Length],
                CreatedAtUtc = baseDate.AddDays(i)
            };

            opportunities.Add(opportunity);
        }

        await db.Opportunities.AddRangeAsync(opportunities, ct);
        await db.SaveChangesAsync(ct);
    }
}
