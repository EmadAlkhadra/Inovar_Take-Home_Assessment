using Inovar_Assessment.Domain;
using Microsoft.EntityFrameworkCore;

namespace Inovar_Assessment.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Opportunity> Opportunities => Set<Opportunity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var opportunity = modelBuilder.Entity<Opportunity>();

        opportunity.HasKey(o => o.Id);

        opportunity.Property(o => o.Title)
            .IsRequired()
            .HasMaxLength(200);

        opportunity.Property(o => o.City)
            .IsRequired()
            .HasMaxLength(100);

        opportunity.Property(o => o.Category)
            .HasConversion<string>()
            .HasMaxLength(50);

        opportunity.Property(o => o.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        opportunity.Property(o => o.AnnualPrice)
            .HasPrecision(18, 2);

        opportunity.HasIndex(o => o.City);
        opportunity.HasIndex(o => o.Category);
        opportunity.HasIndex(o => o.Status);
        opportunity.HasIndex(o => o.CreatedAtUtc);
    }
}
