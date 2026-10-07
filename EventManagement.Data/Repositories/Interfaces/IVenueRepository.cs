
using EventManagement.Data.Entities;
namespace EventManagement.Data.Repositories.Interfaces;

public interface IVenueRepository : IGenericRepository<Venue>
{
    Task<IReadOnlyList<string>> GetDistinctCitiesAsync();
}
