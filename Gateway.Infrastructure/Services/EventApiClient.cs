using System.Net.Http.Json;
using Gateway.Core.Models;

namespace Gateway.Infrastructure.Services;

public interface IEventApiClient
{
    Task<ResponseEnvelope<EventInternalDto>?> GetEventDetailAsync(int id, string lang, string memberUuid);
    Task<ResponseEnvelope<ApplyResponseDto>?> ApplyLuckyDrawAsync(int id, ApplyRequestDto dto);
}

public class EventApiClient : IEventApiClient
{
    private readonly HttpClient _httpClient;
    public EventApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ResponseEnvelope<EventInternalDto>?> GetEventDetailAsync(int id, string lang, string memberUuid)
    {
        return await _httpClient.GetFromJsonAsync<ResponseEnvelope<EventInternalDto>>($"/api/event/{id}/client?lang={lang}&memberUuid={memberUuid}");
    }

    public async Task<ResponseEnvelope<ApplyResponseDto>?> ApplyLuckyDrawAsync(int id, ApplyRequestDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync($"/api/luckydraw/{id}/client/apply", dto);
        return await response.Content.ReadFromJsonAsync<ResponseEnvelope<ApplyResponseDto>>();
    }
}