using Inovar_Assessment.Domain;
using Inovar_Assessment.Domain.Enums;
using Inovar_Assessment.Dtos;
using Inovar_Assessment.Services;

namespace Inovar_Assessment.Tests;

public class ListFilteringTests : IDisposable
{
    private readonly TestDatabase _db = new();
    private readonly OpportunityService _service;

    public ListFilteringTests()
    {
        _service = new OpportunityService(_db.Context);
        Seed();
    }

    public void Dispose()
    {
        _db.Dispose();
        GC.SuppressFinalize(this);
    }

    private void Seed()
    {
        var baseDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        _db.Context.Opportunities.AddRange(
            Make("Damascus", OpportunityCategory.Retail, OpportunityStatus.Published, 100m, baseDate),
            Make("Damascus", OpportunityCategory.Parking, OpportunityStatus.Draft, 300m, baseDate.AddDays(1)),
            Make("Aleppo", OpportunityCategory.Retail, OpportunityStatus.Closed, 200m, baseDate.AddDays(2)),
            Make("Aleppo", OpportunityCategory.Kiosk, OpportunityStatus.Published, 50m, baseDate.AddDays(3)),
            Make("Homs", OpportunityCategory.Retail, OpportunityStatus.Published, 400m, baseDate.AddDays(4)));

        _db.Context.SaveChanges();
    }

    private static Opportunity Make(
        string city, OpportunityCategory category, OpportunityStatus status, decimal price, DateTime created)
        => new()
        {
            Title = $"{category} in {city}",
            City = city,
            Category = category,
            AnnualPrice = price,
            Status = status,
            CreatedAtUtc = created
        };

    [Fact]
    public async Task No_filter_returns_all_records()
    {
        var result = await _service.ListAsync(new OpportunityQueryParameters(), CancellationToken.None);

        Assert.Equal(5, result.TotalCount);
    }

    [Fact]
    public async Task Filters_by_city()
    {
        var result = await _service.ListAsync(
            new OpportunityQueryParameters { City = "Damascus" }, CancellationToken.None);

        Assert.Equal(2, result.TotalCount);
        Assert.All(result.Items, item => Assert.Equal("Damascus", item.City));
    }

    [Fact]
    public async Task Filters_by_status()
    {
        var result = await _service.ListAsync(
            new OpportunityQueryParameters { Status = OpportunityStatus.Published }, CancellationToken.None);

        Assert.Equal(3, result.TotalCount);
        Assert.All(result.Items, item => Assert.Equal(OpportunityStatus.Published, item.Status));
    }

    [Fact]
    public async Task Combines_city_and_category_filters()
    {
        var result = await _service.ListAsync(
            new OpportunityQueryParameters { City = "Aleppo", Category = OpportunityCategory.Retail },
            CancellationToken.None);

        Assert.Equal(1, result.TotalCount);
        Assert.Equal(OpportunityCategory.Retail, result.Items[0].Category);
        Assert.Equal("Aleppo", result.Items[0].City);
    }

    [Fact]
    public async Task Sorts_by_price_descending()
    {
        var result = await _service.ListAsync(
            new OpportunityQueryParameters
            {
                SortBy = OpportunitySortField.AnnualPrice,
                SortDescending = true
            },
            CancellationToken.None);

        var prices = result.Items.Select(i => i.AnnualPrice).ToList();
        Assert.Equal(prices.OrderByDescending(p => p).ToList(), prices);
    }

    [Fact]
    public async Task Paginates_and_reports_correct_metadata()
    {
        var result = await _service.ListAsync(
            new OpportunityQueryParameters { Page = 1, PageSize = 2 }, CancellationToken.None);

        Assert.Equal(5, result.TotalCount);
        Assert.Equal(2, result.Items.Count);
        Assert.Equal(3, result.TotalPages);
        Assert.True(result.HasNextPage);
        Assert.False(result.HasPreviousPage);
    }
}
