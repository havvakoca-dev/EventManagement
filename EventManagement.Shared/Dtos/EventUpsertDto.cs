using System.ComponentModel.DataAnnotations;

namespace EventManagement.Shared.Dtos;

// Input model for creating and updating an event.
// OrganizerId, Status and CreatedAt are intentionally absent: the server sets them.
public class EventUpsertDto:IValidatableObject
{
    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(4000)]
    public string Description { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Capacity must be at least 1.")]
    public int Capacity { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please choose a category.")]
    public int CategoryId { get; set; }

    [Required, StringLength(100)]
    public string VenueName { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string VenueStreet { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string VenueCity { get; set; } = string.Empty;

    [StringLength(20)]
    public string? VenuePostalCode { get; set; }
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var errors = new List<ValidationResult>();
        if (StartDate.Date < DateTime.UtcNow.Date)
        {
            errors.Add(new ValidationResult("The start date cannot be in the past.", new[] { nameof(StartDate) }));
        }
        if (EndDate <= StartDate)
        {
            errors.Add(new ValidationResult("The end date must be after the start date.", new[] { nameof(EndDate) }));
        }
        return errors;
    }
}