using System.Text.Json.Serialization;

namespace DTO.ExternalApi;

public class GenerationDataDto
{
    [JsonPropertyName("from")]
    public DateTime From { get; set; }

    [JsonPropertyName("to")]
    public DateTime To { get; set; }

    [JsonPropertyName("generationmix")]
    public List<GenerationMixDto> GenerationMix { get; set; } = [];
}