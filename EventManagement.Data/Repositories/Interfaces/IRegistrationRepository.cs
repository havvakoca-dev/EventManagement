using  EventManagement.Shared.Common;
using EventManagement.Data.Entities;


namespace EventManagement.Data.Repositories.Interfaces;

public interface IRegistrationRepository :IGenericRepository<Registration>
{
    Task<Registration?>GetByEventAndUserAsync(int eventId, string userId);
   
    Task<int> GetConfirmedCountAsync(int eventId);
    Task<PagedResult<Registration>> GetByUserIdAsync(string userId, int pageNumber, int pageSize);
    Task<Registration?> GetOldestWaitlistedAsync(int eventId);
}
