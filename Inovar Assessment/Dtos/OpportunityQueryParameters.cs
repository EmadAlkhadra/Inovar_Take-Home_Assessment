using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Inovar_Assessment.Domain.Enums;
using Inovar_Assessment.Validation;

namespace Inovar_Assessment.Dtos;

public enum OpportunitySortField
{
    CreatedAtUtc = 0,
    Title = 1,
    AnnualPrice = 2
}

public class OpportunityQueryParameters
{
    public const int MaxPageSize = 100;

    [StringLength(100)]
    public string? City { get; set; }

    [EnumValue<OpportunityCategory>]
    public OpportunityCategory? Category { get; set; }

    [EnumValue<OpportunityStatus>]
    public OpportunityStatus? Status { get; set; }

    [EnumValue<OpportunitySortField>]
    public OpportunitySortField SortBy { get; set; } = OpportunitySortField.CreatedAtUtc;

    [DefaultValue(false)]
    public bool SortDescending { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "page must be 1 or greater.")]
    public int Page { get; set; } = 1;

    [Range(1, MaxPageSize, ErrorMessage = "pageSize must be between 1 and 100.")]
    public int PageSize { get; set; } = 20;
}
