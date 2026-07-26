using System.ComponentModel.DataAnnotations;
using Inovar_Assessment.Domain.Enums;
using Inovar_Assessment.Validation;

namespace Inovar_Assessment.Dtos;

public class CreateOpportunityRequest
{
    [Required(AllowEmptyStrings = false)]
    [StringLength(200, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = false)]
    [StringLength(100, MinimumLength = 1)]
    public string City { get; set; } = string.Empty;

    [EnumValue<OpportunityCategory>]
    public OpportunityCategory Category { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "AnnualPrice must be greater than 0.")]
    public decimal AnnualPrice { get; set; }
}
