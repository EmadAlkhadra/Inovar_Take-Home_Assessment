using Inovar_Assessment.Domain;
using Inovar_Assessment.Domain.Enums;

namespace Inovar_Assessment.Dtos;

public class OpportunityResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public OpportunityCategory Category { get; set; }
    public decimal AnnualPrice { get; set; }
    public OpportunityStatus Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    public static OpportunityResponse FromEntity(Opportunity o) => new()
    {
        Id = o.Id,
        Title = o.Title,
        City = o.City,
        Category = o.Category,
        AnnualPrice = o.AnnualPrice,
        Status = o.Status,
        CreatedAtUtc = o.CreatedAtUtc
    };
}
