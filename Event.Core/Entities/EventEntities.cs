namespace Event.Core.Entities;

public class Event
{
    public int Id { get; set; }
    public int EventType { get; set; } // 0: General, 1: Reservation, 2: LuckyDraw
    public int Capacity { get; set; }  // Sức chứa tối đa (Capacity = 2)
    // public bool IsExposure { get; set; } // Tạm comment lại để dành thực hành Migration 2!

    public ICollection<EventTranslation> Translations { get; set; } = new List<EventTranslation>();
    public ICollection<Applicant> Applicants { get; set; } = new List<Applicant>();
}

public class EventTranslation
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string LanguageCode { get; set; } = string.Empty; // "ko", "en"
    public string Title { get; set; } = string.Empty;
    public Event Event { get; set; } = null!;
}

public class Applicant
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string MemberUuid { get; set; } = string.Empty;
    public string Tier { get; set; } = string.Empty; // "GOLD", "SILVER", "BRONZE"
    public DateTime AppliedAt { get; set; }
    public Event Event { get; set; } = null!;
}