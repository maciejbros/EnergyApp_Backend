using System.Text.Json;
using DTO.ExternalApi;

namespace DAL.Http;

public class CarbonIntensityClient
{
    private readonly HttpClient _httpClient;

    public CarbonIntensityClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("https://api.carbonintensity.org.uk/");
    }

    public async Task<GenerationResponseDto?> GetGenerationAsync(DateTime from, DateTime to)
    {
        var fromString = from.ToUniversalTime().ToString("yyyy-MM-ddTHH:mmZ");
        var toString = to.ToUniversalTime().ToString("yyyy-MM-ddTHH:mmZ");

        var response = await _httpClient.GetAsync($"generation/{fromString}/{toString}");

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<GenerationResponseDto>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
    }
}