using Event.Core.Models;
using Event.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace Event.API.Controllers;

[ApiController]
[Route("api/luckydraw")]
public class LuckyDrawController : ControllerBase
{
    private readonly IEventService _eventService;
    public LuckyDrawController(IEventService eventService) => _eventService = eventService;

    [HttpPost("{id}/client/apply")]
    public async Task<IActionResult> Apply(int id, [FromBody] ApplyRequestDto dto)
    {
        var result = await _eventService.ApplyLuckyDrawAsync(id, dto);
        return Ok(ResponseEnvelope<ApplyResponseDto>.Ok(result));
    }
}