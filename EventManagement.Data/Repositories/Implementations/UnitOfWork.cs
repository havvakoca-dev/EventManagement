using EventManagement.Data.Repositories.Interfaces;

namespace EventManagement.Data.Repositories.Implementations;

public class UnitOfWork(
    EventManagementDbContext context,
    IEventRepository events,
    ICategoryRepository categories,
    IVenueRepository venues,
    IRegistrationRepository registrations,
    IOrganizerRequestRepository organizerRequests) : IUnitOfWork
{
    public IEventRepository Events { get; } = events;
    public ICategoryRepository Categories { get; } = categories;
    public IVenueRepository Venues { get; } = venues;
    public IRegistrationRepository Registrations { get; } = registrations;
    public IOrganizerRequestRepository OrganizerRequests { get; } = organizerRequests;

    public Task<int> SaveChangesAsync() => context.SaveChangesAsync();
}