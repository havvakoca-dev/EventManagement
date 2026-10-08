

namespace EventManagement.Data.Repositories.Interfaces;

public interface IUnitOfWork 
{
        IEventRepository Events { get; }
        ICategoryRepository Categories { get; }
        IVenueRepository Venues { get; }
        IRegistrationRepository Registrations { get; }
        IOrganizerRequestRepository OrganizerRequests { get; }

    Task<int> SaveChangesAsync();
    
}
