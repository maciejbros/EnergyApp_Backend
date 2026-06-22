using DAL.Http;
using DTO.ExternalApi;
using IDAL;

namespace DAL.Repositories;

public class CarbonIntensityRepository : ICarbonIntensityRepository
{
    private readonly CarbonIntensityClient _carbonIntensityClient;

    public CarbonIntensityRepository(CarbonIntensityClient carbonIntensityClient)
    {
        _carbonIntensityClient = carbonIntensityClient;
    }

    public async Task<GenerationResponseDto?> GetGenerationAsync(DateTime from, DateTime to)
    {
        return await _carbonIntensityClient.GetGenerationAsync(from, to);
    }
}