namespace EventManagement.Services.Results;

public enum RegistrationResult
{
    Success,
    EventNotFound,
    EventNotOpen,
    OrganizerCannotRegister,
    AlreadyRegistered,
    Waitlisted,
    RegistrationNotFound
}