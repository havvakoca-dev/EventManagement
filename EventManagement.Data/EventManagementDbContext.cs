using EventManagement.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EventManagement.Shared.Enums;

namespace EventManagement.Data;

public class EventManagementDbContext(DbContextOptions<EventManagementDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    private const string DemoOrganizerId = "b2c3d4e5-0001-4000-8000-000000000001";
    public DbSet<Event> Events { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Venue> Venues { get; set; }
    public DbSet<Registration> Registrations { get; set; }
    public DbSet<OrganizerRequest> OrganizerRequests { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(EventManagementDbContext).Assembly);

        SeedRoles(builder);
        SeedCategories(builder);
        SeedVenues(builder);
        SeedOrganizer(builder);
        SeedEvents(builder);
    }

    private static void SeedCategories(ModelBuilder builder)
    {
        builder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Concert" },
            new Category { Id = 2, Name = "Conference" },
            new Category { Id = 3, Name = "Workshop" },
            new Category { Id = 4, Name = "Sports" },
            new Category { Id = 5, Name = "Exhibition" },
            new Category { Id = 6, Name = "Networking" },
            new Category { Id = 7, Name = "Festival" },
            new Category { Id = 8, Name = "Charity" },
            new Category { Id = 9, Name = "Theatre" },
            new Category { Id = 10, Name = "Other" }
        );
    }

    private static void SeedRoles(ModelBuilder builder)
    {
        builder.Entity<IdentityRole>().HasData(
            new IdentityRole
            {
                Id = "a1b2c3d4-0001-4000-8000-000000000001",
                Name = "Admin",
                NormalizedName = "ADMIN",
                ConcurrencyStamp = "a1b2c3d4-1001-4000-8000-000000000001"
            },
            new IdentityRole
            {
                Id = "a1b2c3d4-0002-4000-8000-000000000002",
                Name = "Organizer",
                NormalizedName = "ORGANIZER",
                ConcurrencyStamp = "a1b2c3d4-1002-4000-8000-000000000002"
            },
            new IdentityRole
            {
                Id = "a1b2c3d4-0003-4000-8000-000000000003",
                Name = "Participant",
                NormalizedName = "PARTICIPANT",
                ConcurrencyStamp = "a1b2c3d4-1003-4000-8000-000000000003"
            }
        );
    }
    private static void SeedVenues(ModelBuilder builder)
    {
        builder.Entity<Venue>().HasData(
            new Venue { Id = 1, Name = "Ancienne Belgique", Street = "Anspachlaan 110", City = "Brussel", PostalCode = "1000" },
            new Venue { Id = 2, Name = "Bozar", Street = "Ravensteinstraat 23", City = "Brussel", PostalCode = "1000" },
            new Venue { Id = 3, Name = "Stadsschouwburg Leuven", Street = "Naamsestraat 96", City = "Leuven", PostalCode = "3000" },
            new Venue { Id = 4, Name = "Antwerps Sportpaleis", Street = "Schijnpoortweg 119", City = "Antwerpen", PostalCode = "2170" }
        );
    }
    private static void SeedOrganizer(ModelBuilder builder)
    {

        builder.Entity<ApplicationUser>().HasData(
            new ApplicationUser
            {
                Id = DemoOrganizerId,
                UserName = "organizer@eventmanagement.local",
                NormalizedUserName = "ORGANIZER@EVENTMANAGEMENT.LOCAL",
                Email = "organizer@eventmanagement.local",
                NormalizedEmail = "ORGANIZER@EVENTMANAGEMENT.LOCAL",
                EmailConfirmed = true,
                FullName = "Demo Organizer",
                IsActive = true,
                CreatedAt = new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Utc),
                SecurityStamp = "b2c3d4e5-1001-4000-8000-000000000001",
                ConcurrencyStamp = "b2c3d4e5-2001-4000-8000-000000000001"
            });

        // Demo organizatore "Organizer" rolünü bağlayan satır (AspNetUserRoles)
        builder.Entity<IdentityUserRole<string>>().HasData(
            new IdentityUserRole<string>
            {
                UserId = DemoOrganizerId,
                RoleId = "a1b2c3d4-0002-4000-8000-000000000002"
            });
    }
    private static void SeedEvents(ModelBuilder builder)
    {
        var createdAt = new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Utc);
        builder.Entity<Event>().HasData(
            new Event
            {
                Id = 1,
                Title = "Indie Night Brussels",
                Description = "An evening of live indie and alternative music with three up-and-coming bands.",
                StartDate = new DateTime(2026, 11, 14, 19, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2026, 11, 14, 22, 30, 0, DateTimeKind.Utc),
                Capacity = 500,
                Status = EventStatus.Published,
                CreatedAt = createdAt,
                CategoryId = 1,
                VenueId = 1,
                OrganizerId = DemoOrganizerId
            },
            new Event
            {
                Id = 2,
                Title = "Modern Art Weekend",
                Description = "Guided tours and talks on contemporary art, with short workshops for visitors.",
                StartDate = new DateTime(2026, 11, 21, 9, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2026, 11, 22, 17, 0, 0, DateTimeKind.Utc),
                Capacity = 200,
                Status = EventStatus.Published,
                CreatedAt = createdAt,
                CategoryId = 5,
                VenueId = 2,
                OrganizerId = DemoOrganizerId
            },
            new Event
            {
                Id = 3,
                Title = "Leuven Theatre Evening",
                Description = "A contemporary stage play followed by a Q&A with the cast.",
                StartDate = new DateTime(2026, 12, 5, 18, 30, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2026, 12, 5, 21, 0, 0, DateTimeKind.Utc),
                Capacity = 300,
                Status = EventStatus.Published,
                CreatedAt = createdAt,
                CategoryId = 9,
                VenueId = 3,
                OrganizerId = DemoOrganizerId
            },
            new Event
            {
                Id = 4,
                Title = "Winter Charity Run",
                Description = "A 5 km and 10 km charity run. All proceeds go to local community projects.",
                StartDate = new DateTime(2026, 12, 13, 8, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2026, 12, 13, 12, 0, 0, DateTimeKind.Utc),
                Capacity = 1000,
                Status = EventStatus.Published,
                CreatedAt = createdAt,
                CategoryId = 8,
                VenueId = 4,
                OrganizerId = DemoOrganizerId
            },
            new Event
            {
                Id = 5,
                Title = "Tech Careers Networking",
                Description = "Meet developers, analysts and recruiters from Belgian tech companies.",
                StartDate = new DateTime(2027, 1, 20, 17, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2027, 1, 20, 20, 0, 0, DateTimeKind.Utc),
                Capacity = 80,
                Status = EventStatus.Published,
                CreatedAt = createdAt,
                CategoryId = 6,
                VenueId = 2,
                OrganizerId = DemoOrganizerId
            },
            new Event
            {
                Id = 6,
                Title = "Hands-on Photography Workshop",
                Description = "A small-group workshop on composition and lighting. Limited places.",
                StartDate = new DateTime(2027, 2, 6, 13, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2027, 2, 6, 16, 0, 0, DateTimeKind.Utc),
                Capacity = 2,
                Status = EventStatus.Published,
                CreatedAt = createdAt,
                CategoryId = 3,
                VenueId = 3,
                OrganizerId = DemoOrganizerId
            }
    
        );
    }
}