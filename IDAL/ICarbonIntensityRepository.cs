using DTO.ExternalApi;

namespace IDAL;

public interface ICarbonIntensityRepository
{
    Task<GenerationResponseDto?> GetGenerationAsync(DateTime from, DateTime to);
}