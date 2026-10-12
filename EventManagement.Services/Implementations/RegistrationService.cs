using EventManagement.Data.Entities;
using EventManagement.Data.Repositories.Interfaces;
using EventManagement.Services.Interfaces;
using EventManagement.Services.Mapping;
using EventManagement.Services.Results;
using EventManagement.Shared.Common;
using EventManagement.Shared.Dtos;
using EventManagement.Shared.Enums;

namespace EventManagement.Services.Implementations;

public class RegistrationService(IUnitOfWork unitOfWork) : IRegistrationService
{
    public async Task<RegistrationResult> RegisterAsync(int eventId, string userId)
    {
        var eventItem = await unitOfWork.Events.GetByIdAsync(eventId);
        if (eventItem is null)
            return RegistrationResult.EventNotFound;

        // New rule: only Published events accept registrations.
        if (eventItem.Status != EventStatus.Published)
            return RegistrationResult.EventNotOpen;

        if (eventItem.OrganizerId == userId)
            return RegistrationResult.OrganizerCannotRegister;

        var existing = await unitOfWork.Registrations.GetByEventAndUserAsync(eventId, userId);
        if (existing is not null && existing.Status != RegistrationStatus.Cancelled)
            return RegistrationResult.AlreadyRegistered;

        var confirmedCount = await unitOfWork.Registrations.GetConfirmedCountAsync(eventId);
        var isFull = confirmedCount >= eventItem.Capacity;
        var newStatus = isFull ? RegistrationStatus.Waitlisted : RegistrationStatus.Confirmed;

        if (existing is not null)
        {
            // Re-activating a cancelled registration.
            existing.Status = newStatus;
            // Reset the date, otherwise the person would jump the waiting list queue.
            existing.RegisteredAt = DateTime.UtcNow;
            unitOfWork.Registrations.Update(existing);
        }
        else
        {
            await unitOfWork.Registrations.AddAsync(new Registration
            {
                EventId = eventId,
                UserId = userId,
                Status = newStatus
            });
        }

        await unitOfWork.SaveChangesAsync();

        return isFull ? RegistrationResult.Waitlisted : RegistrationResult.Success;
    }

    public async Task<RegistrationResult> CancelAsync(int eventId, string userId)
    {
        var registration = await unitOfWork.Registrations.GetByEventAndUserAsync(eventId, userId);

        // No registration, or it was already cancelled.
        if (registration is null || registration.Status == RegistrationStatus.Cancelled)
            return RegistrationResult.RegistrationNotFound;

        var wasConfirmed = registration.Status == RegistrationStatus.Confirmed;
        registration.Status = RegistrationStatus.Cancelled;
        unitOfWork.Registrations.Update(registration);

        // A freed seat goes to the oldest person on the waiting list.
        if (wasConfirmed)
        {
            var nextInLine = await unitOfWork.Registrations.GetOldestWaitlistedAsync(eventId);
            if (nextInLine is not null)
            {
                nextInLine.Status = RegistrationStatus.Confirmed;
                unitOfWork.Registrations.Update(nextInLine);
            }
        }

        // One SaveChanges: the cancellation and the promotion succeed or fail together.
        await unitOfWork.SaveChangesAsync();

        return RegistrationResult.Success;
    }

    public async Task<PagedResult<RegistrationDto>> GetMyRegistrationsAsync(string userId, int pageNumber, int pageSize)
    {
        var page = await unitOfWork.Registrations.GetByUserIdAsync(userId, pageNumber, pageSize);
        return page.ToDto();
    }
}