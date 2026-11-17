using EventManagement.Data.Entities;


namespace EventManagement.Data.Repositories.Interfaces;

public interface IOrganizerRequestRepository :IGenericRepository<OrganizerRequest>
{
    Task<List<OrganizerRequest>> GetPendingRequestsWithUserAsync();
    Task<OrganizerRequest?> GetLatestForUserAsync(string userId);
}
