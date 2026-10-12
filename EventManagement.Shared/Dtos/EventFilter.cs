using System.ComponentModel.DataAnnotations;

namespace EventManagement.Shared.Dtos;

// Query model for the event list: replaces the six separate parameters.
public class EventFilter : IValidatableObject
{
    public int? CategoryId { get; set; }
    public string? City { get; set; }
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }

    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    // Upper limit protects the API from huge page requests.
    [Range(1, 100)]
    public int PageSize { get; set; } = 10;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FromDate.HasValue && ToDate.HasValue && FromDate > ToDate)
        {
            yield return new ValidationResult(
                "From date cannot be later than to date.",
                [nameof(FromDate), nameof(ToDate)]);
        }
    }
}