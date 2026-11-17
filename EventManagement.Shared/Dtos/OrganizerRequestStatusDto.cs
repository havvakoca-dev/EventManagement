using EventManagement.Shared.Enums;
using System.Text.Json.Serialization;

namespace EventManagement.Shared.Dtos;

// The logged-in user's latest organizer request. Status is null when none was sent.
public class OrganizerRequestStatusDto
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public RequestStatus? Status { get; set; }
    public DateTime? RequestedAt { get; set; }
}