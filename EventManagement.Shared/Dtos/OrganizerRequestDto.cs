using EventManagement.Shared.Enums;
using System.Text.Json.Serialization;

namespace EventManagement.Shared.Dtos;

// Output model for the admin's list of organizer requests.
public class OrganizerRequestDto
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string UserFullName { get; set; } = string.Empty;
    public string? UserEmail { get; set; }
    public DateTime RequestedAt { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public RequestStatus Status { get; set; }
}
