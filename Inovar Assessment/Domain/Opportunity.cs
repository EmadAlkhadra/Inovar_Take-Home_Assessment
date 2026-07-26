using Inovar_Assessment.Domain.Enums;

namespace Inovar_Assessment.Domain;

public class Opportunity
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public OpportunityCategory Category { get; set; }
    public decimal AnnualPrice { get; set; }
    public OpportunityStatus Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
