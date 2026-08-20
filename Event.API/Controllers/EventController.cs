using Event.Core.Models;
using Event.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace Event.API.Controllers;

[ApiController]
[Route("api/event")]
public class EventController : ControllerBase
{
    private readonly IEventService _eventService;
    public EventController(IEventService eventService) => _eventService = eventService;

    [HttpGet("{id}/client")]
    public async Task<IActionResult> GetDetail(int id, [FromQuery] string lang, [FromQuery] string memberUuid)
    {
        var result = await _eventService.GetEventDetailAsync(id, lang, memberUuid);
        return Ok(ResponseEnvelope<EventInternalDto>.Ok(result));
    }
}