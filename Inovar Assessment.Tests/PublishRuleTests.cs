using Inovar_Assessment.Domain;
using Inovar_Assessment.Domain.Enums;
using Inovar_Assessment.Domain.Exceptions;
using Inovar_Assessment.Services;

namespace Inovar_Assessment.Tests;

public class PublishRuleTests : IDisposable
{
    private readonly TestDatabase _db = new();
    private readonly OpportunityService _service;

    public PublishRuleTests()
    {
        _service = new OpportunityService(_db.Context);
    }

    public void Dispose()
    {
        _db.Dispose();
        GC.SuppressFinalize(this);
    }

    private async Task<int> SeedAsync(OpportunityStatus status)
    {
        var opportunity = new Opportunity
        {
            Title = "Test opportunity",
            City = "Damascus",
            Category = OpportunityCategory.Retail,
            AnnualPrice = 1000m,
            Status = status,
            CreatedAtUtc = DateTime.UtcNow
        };

        _db.Context.Opportunities.Add(opportunity);
        await _db.Context.SaveChangesAsync();
        return opportunity.Id;
    }

    [Fact]
    public async Task Publishing_a_Draft_sets_the_status_to_Published()
    {
        var id = await SeedAsync(OpportunityStatus.Draft);

        var result = await _service.PublishAsync(id, CancellationToken.None);

        Assert.Equal(OpportunityStatus.Published, result.Status);
    }

    [Fact]
    public async Task Publishing_a_Closed_opportunity_throws()
    {
        var id = await SeedAsync(OpportunityStatus.Closed);

        await Assert.ThrowsAsync<InvalidOpportunityStateException>(
            () => _service.PublishAsync(id, CancellationToken.None));
    }

    [Fact]
    public async Task Publishing_an_already_Published_opportunity_throws()
    {
        var id = await SeedAsync(OpportunityStatus.Published);

        await Assert.ThrowsAsync<InvalidOpportunityStateException>(
            () => _service.PublishAsync(id, CancellationToken.None));
    }

    [Fact]
    public async Task Publishing_a_non_existent_id_throws_not_found()
    {
        await Assert.ThrowsAsync<OpportunityNotFoundException>(
            () => _service.PublishAsync(999, CancellationToken.None));
    }
}
