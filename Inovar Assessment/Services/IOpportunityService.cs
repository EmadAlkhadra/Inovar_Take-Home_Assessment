using Inovar_Assessment.Dtos;

namespace Inovar_Assessment.Services;

public interface IOpportunityService
{
    Task<PagedResult<OpportunityResponse>> ListAsync(
        OpportunityQueryParameters query, CancellationToken ct);

    Task<OpportunityResponse?> GetByIdAsync(int id, CancellationToken ct);

    Task<OpportunityResponse> CreateAsync(CreateOpportunityRequest request, CancellationToken ct);

    Task<OpportunityResponse> PublishAsync(int id, CancellationToken ct);

    Task DeleteAsync(int id, CancellationToken ct);
}
