using System.Net.Http.Json;
using System.Text.Json;
using HoopsPulse.GameWatcher.models;
using HoopsPulse.GameWatcher.models.responses;

namespace HoopsPulse.GameWatcher.clients;
public class BallDontLieClient : IBallDontLieClient
{
    private readonly HttpClient _httpClient;

    public BallDontLieClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<BallDontLieGame>> GetGamesForDateAsync(DateOnly date)
    {
        var dateStr = date.ToString("yyyy-MM-dd");
        var response = await _httpClient.GetAsync($"games?dates[]={dateStr}");
        response.EnsureSuccessStatusCode();
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        };

        var result = await response.Content.ReadFromJsonAsync<BallDontLieGameResponse>(options);
        return result?.Data ?? []; 
    }
}
