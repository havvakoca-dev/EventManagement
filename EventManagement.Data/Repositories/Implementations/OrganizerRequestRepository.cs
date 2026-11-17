using EventManagement.Data.Entities;
using EventManagement.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using  EventManagement.Shared.Enums;


namespace EventManagement.Data.Repositories.Implementations
{
    public class OrganizerRequestRepository : GenericRepository<OrganizerRequest>, IOrganizerRequestRepository
    {
        public OrganizerRequestRepository(EventManagementDbContext context) : base(context)
        {
        }

        public async Task<List<OrganizerRequest>> GetPendingRequestsWithUserAsync()
        {
            return await _dbSet
                .Include(r => r.User)
                .Where(r => r.Status == RequestStatus.Pending)
                .OrderBy(r => r.RequestedAt)
                .ToListAsync();
        }
        public async Task<OrganizerRequest?> GetLatestForUserAsync(string userId)
        {
            return await _dbSet
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.RequestedAt)
                .FirstOrDefaultAsync();
        }
    }
}