using Inovar_Assessment.Data;
using Inovar_Assessment.Domain;
using Inovar_Assessment.Domain.Enums;
using Inovar_Assessment.Domain.Exceptions;
using Inovar_Assessment.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Inovar_Assessment.Services;

public class OpportunityService(AppDbContext db) : IOpportunityService
{
    public async Task<PagedResult<OpportunityResponse>> ListAsync(
        OpportunityQueryParameters query, CancellationToken ct)
    {
        IQueryable<Opportunity> q = db.Opportunities.AsNoTracking();

        q = ApplyFilters(q, query);
        q = ApplySorting(q, query);

        var totalCount = await q.CountAsync(ct);

        var items = await q
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(o => OpportunityResponse.FromEntity(o))
            .ToListAsync(ct);

        return new PagedResult<OpportunityResponse>(
            items, query.Page, query.PageSize, totalCount);
    }

    public static IQueryable<Opportunity> ApplyFilters(
        IQueryable<Opportunity> source, OpportunityQueryParameters query)
    {
        if (!string.IsNullOrWhiteSpace(query.City))
        {
            source = source.Where(o => o.City == query.City);
        }

        if (query.Category is { } category)
        {
            source = source.Where(o => o.Category == category);
        }

        if (query.Status is { } status)
        {
            source = source.Where(o => o.Status == status);
        }

        return source;
    }

    private static IQueryable<Opportunity> ApplySorting(
        IQueryable<Opportunity> source, OpportunityQueryParameters query)
    {
        return (query.SortBy, query.SortDescending) switch
        {
            (OpportunitySortField.Title, false) => source.OrderBy(o => o.Title).ThenBy(o => o.Id),
            (OpportunitySortField.Title, true) => source.OrderByDescending(o => o.Title).ThenBy(o => o.Id),
            (OpportunitySortField.AnnualPrice, false) => source.OrderBy(o => o.AnnualPrice).ThenBy(o => o.Id),
            (OpportunitySortField.AnnualPrice, true) => source.OrderByDescending(o => o.AnnualPrice).ThenBy(o => o.Id),
            (OpportunitySortField.CreatedAtUtc, true) => source.OrderByDescending(o => o.CreatedAtUtc).ThenBy(o => o.Id),
            _ => source.OrderBy(o => o.CreatedAtUtc).ThenBy(o => o.Id),
        };
    }

    public async Task<OpportunityResponse?> GetByIdAsync(int id, CancellationToken ct)
    {
        var entity = await db.Opportunities
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id, ct);

        return entity is null ? null : OpportunityResponse.FromEntity(entity);
    }

    public async Task<OpportunityResponse> CreateAsync(
        CreateOpportunityRequest request, CancellationToken ct)
    {
        var entity = new Opportunity
        {
            Title = request.Title.Trim(),
            City = request.City.Trim(),
            Category = request.Category,
            AnnualPrice = request.AnnualPrice,
            Status = OpportunityStatus.Draft,
            CreatedAtUtc = DateTime.UtcNow
        };

        db.Opportunities.Add(entity);
        await db.SaveChangesAsync(ct);

        return OpportunityResponse.FromEntity(entity);
    }

    public async Task<OpportunityResponse> PublishAsync(int id, CancellationToken ct)
    {
        var entity = await db.Opportunities.FirstOrDefaultAsync(o => o.Id == id, ct)
                     ?? throw new OpportunityNotFoundException(id);

        if (entity.Status == OpportunityStatus.Published)
        {
            throw new InvalidOpportunityStateException("Opportunity is already published.");
        }

        if (entity.Status == OpportunityStatus.Closed)
        {
            throw new InvalidOpportunityStateException("A closed opportunity cannot be published.");
        }

        entity.Status = OpportunityStatus.Published;
        await db.SaveChangesAsync(ct);

        return OpportunityResponse.FromEntity(entity);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await db.Opportunities.FirstOrDefaultAsync(o => o.Id == id, ct)
                     ?? throw new OpportunityNotFoundException(id);

        db.Opportunities.Remove(entity);
        await db.SaveChangesAsync(ct);
    }
}
