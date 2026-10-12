using EventManagement.Services.Results;
using EventManagement.Shared.Common;
using EventManagement.Shared.Dtos;

namespace EventManagement.Services.Interfaces;

public interface IRegistrationService
{
    Task<RegistrationResult> RegisterAsync(int eventId, string userId);
    Task<RegistrationResult> CancelAsync(int eventId, string userId);
    Task<PagedResult<RegistrationDto>> GetMyRegistrationsAsync(string userId, int pageNumber, int pageSize);
}