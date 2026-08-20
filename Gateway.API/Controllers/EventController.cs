using Gateway.Core.Models;
using Gateway.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace Gateway.API.Controllers;

[ApiController]
[Route("api/events")]
public class EventController : ControllerBase
{
    private readonly IEventApiClient _eventApiClient;
    public EventController(IEventApiClient eventApiClient) => _eventApiClient = eventApiClient;

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDetail(int id, [FromHeader(Name = "Accept-Language")] string? lang)
    {
        string memberUuid = Request.Headers["X-Member-Uuid"].ToString();
        string targetLang = string.IsNullOrEmpty(lang) ? "ko" : lang;

        var internalRes = await _eventApiClient.GetEventDetailAsync(id, targetLang, memberUuid);
        if (internalRes == null || internalRes.Code != 0 || internalRes.Data == null)
        {
            return Ok(ResponseEnvelope<EventClientDto>.Fail(internalRes?.Code ?? 5000, internalRes?.Message ?? "Error"));
        }

        var data = internalRes.Data;
        var trans = data.Translations.FirstOrDefault(t => t.LanguageCode == targetLang) 
                    ?? data.Translations.FirstOrDefault();

        var clientDto = new EventClientDto
        {
            Id = data.Id,
            Title = trans?.Title ?? string.Empty,
            HasApplied = data.HasApplied,
            IsFull = data.IsFull,
            IsExposure = data.IsExposure
        };

        return Ok(ResponseEnvelope<EventClientDto>.Ok(clientDto));
    }

    [HttpPost("{id}/apply")]
    public async Task<IActionResult> Apply(int id, [FromBody] ApplyClientRequest req)
    {
        string memberUuid = Request.Headers["X-Member-Uuid"].ToString();
        string tier = Request.Headers["X-Member-Tier"].ToString();

        if (string.IsNullOrEmpty(memberUuid))
            return Ok(ResponseEnvelope<ApplyClientResponse>.Fail(4000, "Missing X-Member-Uuid header"));

        if (!req.IsConsentAgreed)
            return Ok(ResponseEnvelope<ApplyClientResponse>.Fail(4004, "Consent is required"));

        var internalRes = await _eventApiClient.ApplyLuckyDrawAsync(id, new ApplyRequestDto
        {
            MemberUuid = memberUuid,
            Tier = tier,
            IsConsentAgreed = req.IsConsentAgreed
        });

        if (internalRes == null || internalRes.Code != 0 || internalRes.Data == null)
        {
            return Ok(ResponseEnvelope<ApplyClientResponse>.Fail(internalRes?.Code ?? 5000, internalRes?.Message ?? "Error"));
        }

        return Ok(ResponseEnvelope<ApplyClientResponse>.Ok(new ApplyClientResponse { IsValid = internalRes.Data.IsValid }));
    }
}