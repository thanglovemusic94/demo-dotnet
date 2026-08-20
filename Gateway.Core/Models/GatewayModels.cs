namespace Gateway.Core.Models;

public class ResponseEnvelope<T>
{
    public int Code { get; set; }
    public string Message { get; set; } = "Success";
    public T? Data { get; set; }

    public static ResponseEnvelope<T> Ok(T data) => new() { Code = 0, Message = "Success", Data = data };
    public static ResponseEnvelope<T> Fail(int code, string message) => new() { Code = code, Message = message, Data = default };
}

public class EventClientDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool HasApplied { get; set; }
    public bool IsFull { get; set; }
    public bool IsExposure { get; set; }
}

public class ApplyClientRequest
{
    public bool IsConsentAgreed { get; set; }
}

public class ApplyClientResponse
{
    public bool IsValid { get; set; }
}

public class EventInternalDto
{
    public int Id { get; set; }
    public int EventType { get; set; }
    public int Capacity { get; set; }
    public int AppliedCount { get; set; }
    public bool HasApplied { get; set; }
    public bool IsFull { get; set; }
    public bool IsExposure { get; set; }
    public List<EventTranslationDto> Translations { get; set; } = new();
}

public class EventTranslationDto
{
    public string LanguageCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
}

public class ApplyRequestDto
{
    public string MemberUuid { get; set; } = string.Empty;
    public string Tier { get; set; } = string.Empty;
    public bool IsConsentAgreed { get; set; }
}

public class ApplyResponseDto
{
    public bool IsValid { get; set; }
    public int ApplicantId { get; set; }
    public bool HasApplied { get; set; }
    public bool IsFull { get; set; }
}