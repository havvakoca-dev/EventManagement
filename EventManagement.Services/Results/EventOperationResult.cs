namespace EventManagement.Services.Results;

public enum EventOperationResult
{
    Success,
    NotFound,
    Forbidden,
    InvalidState,
    InvalidEndDate
}