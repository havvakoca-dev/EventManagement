using EventManagement.Shared.Enums;

namespace EventManagement.Shared.Dtos;

// Output model for "My registrations": the registration plus basic event info.
public class RegistrationDto
{
    public int Id { get; set; }
    public RegistrationStatus Status { get; set; }
    public DateTime RegisteredAt { get; set; }

    public int EventId { get; set; }
    public string EventTitle { get; set; } = string.Empty;
    public DateTime EventStartDate { get; set; }
    public DateTime EventEndDate { get; set; }

    // Lets the page show "cancelled" for events the organizer or an admin cancelled.
    public EventStatus EventStatus { get; set; }

    public string CategoryName { get; set; } = string.Empty;
    public string VenueName { get; set; } = string.Empty;
    public string VenueCity { get; set; } = string.Empty;
}