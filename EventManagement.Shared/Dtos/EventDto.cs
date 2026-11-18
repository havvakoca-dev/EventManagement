using EventManagement.Shared.Enums;

namespace EventManagement.Shared.Dtos;

// Output model: what the API returns to the client. No navigation properties.
public class EventDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int Capacity { get; set; }
    public EventStatus Status { get; set; }

    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;

    public string VenueName { get; set; } = string.Empty;
    public string VenueStreet { get; set; } = string.Empty;
    public string VenueCity { get; set; } = string.Empty;
    public string? VenuePostalCode { get; set; }

    public string OrganizerId { get; set; } = string.Empty;

    // Only filled when the Organizer was loaded (detail and admin queries).
    public string? OrganizerName { get; set; }

    // Only set for a logged-in user: their registration status in this event.
    // Null means "not registered" (cancelled registrations also come out as null).
    public RegistrationStatus? MyRegistrationStatus { get; set; }
    // Only filled on the detail endpoint. Lists leave it at 0.
    public int ConfirmedCount { get; set; }
}