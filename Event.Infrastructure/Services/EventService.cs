using Event.Core.Entities;
using Event.Core.Exceptions;
using Event.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Event.Infrastructure.Services;

public interface IEventService
{
    Task<EventInternalDto> GetEventDetailAsync(int id, string lang, string memberUuid);
    Task<ApplyResponseDto> ApplyLuckyDrawAsync(int id, ApplyRequestDto dto);
}

public class EventService : IEventService
{
    private readonly EventContext _context;
    public EventService(EventContext context) => _context = context;

    public async Task<EventInternalDto> GetEventDetailAsync(int id, string lang, string memberUuid)
    {
        var ev = await _context.Events
            .Include(e => e.Translations)
            .Include(e => e.Applicants)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (ev == null)
            throw new Care4MeException(4041, "Event not found");

        int appliedCount = ev.Applicants.Count;
        bool hasApplied = !string.IsNullOrEmpty(memberUuid) && ev.Applicants.Any(a => a.MemberUuid == memberUuid);

        // Kiểm tra an toàn cho cột IsExposure
        bool isExposureVal = true;
        var prop = typeof(Event.Core.Entities.Event).GetProperty("IsExposure");
        if (prop != null)
        {
            isExposureVal = (bool)(prop.GetValue(ev) ?? true);
        }

        return new EventInternalDto
        {
            Id = ev.Id,
            EventType = ev.EventType,
            Capacity = ev.Capacity,
            AppliedCount = appliedCount,
            HasApplied = hasApplied,
            IsFull = appliedCount >= ev.Capacity,
            IsExposure = isExposureVal,
            Translations = ev.Translations.Select(t => new EventTranslationDto
            {
                LanguageCode = t.LanguageCode,
                Title = t.Title
            }).ToList()
        };
    }

    public async Task<ApplyResponseDto> ApplyLuckyDrawAsync(int id, ApplyRequestDto dto)
    {
        var ev = await _context.Events
            .Include(e => e.Applicants)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (ev == null) throw new Care4MeException(4041, "Event not found");
        if (ev.EventType != 2) throw new Care4MeException(4001, "Invalid event type");
        if (ev.Applicants.Any(a => a.MemberUuid == dto.MemberUuid)) throw new Care4MeException(4002, "Already applied");
        if (ev.Applicants.Count >= ev.Capacity) throw new Care4MeException(4003, "Full");

        var applicant = new Applicant
        {
            EventId = id,
            MemberUuid = dto.MemberUuid,
            Tier = dto.Tier,
            AppliedAt = DateTime.UtcNow
        };

        _context.Applicants.Add(applicant);
        await _context.SaveChangesAsync();

        return new ApplyResponseDto
        {
            IsValid = true,
            ApplicantId = applicant.Id,
            HasApplied = true,
            IsFull = ev.Applicants.Count >= ev.Capacity
        };
    }
}