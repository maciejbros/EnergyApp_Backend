using System.Text.Json.Serialization;

namespace DTO.ExternalApi;

public class GenerationMixDto
{
    [JsonPropertyName("fuel")]
    public string Fuel { get; set; } = string.Empty;

    [JsonPropertyName("perc")]
    public double Percentage { get; set; }
}