namespace EventManagement.Services.Results;

public enum OrganizerRequestResult
{
    Success,
    AlreadyPending,
    AlreadyOrganizer,
    NotFound,
    InvalidState
}