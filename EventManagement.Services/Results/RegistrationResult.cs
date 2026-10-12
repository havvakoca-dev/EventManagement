namespace EventManagement.Services.Results;

public enum RegistrationResult
{
    Success,
    EventNotFound,
    OrganizerCannotRegister,
    AlreadyRegistered,
    Waitlisted,
    RegistrationNotFound
}