using DTO.ExternalApi;
using IDAL;

namespace BLL.Tests.Fakes;

public class FakeCarbonIntensityRepository : ICarbonIntensityRepository
{
    private readonly GenerationResponseDto? _response;

    public FakeCarbonIntensityRepository(GenerationResponseDto? response)
    {
        _response = response;
    }

    public Task<GenerationResponseDto?> GetGenerationAsync(DateTime from, DateTime to)
    {
        return Task.FromResult(_response);
    }
}