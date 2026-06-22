using BLL.Helpers;
using DTO.ExternalApi;
using DTO.Responses;
using IBLL;
using IDAL;

namespace BLL.Services;

public class EnergyMixService : IEnergyMixService
{
    private readonly ICarbonIntensityRepository _carbonIntensityRepository;

    public EnergyMixService(ICarbonIntensityRepository carbonIntensityRepository)
    {
        _carbonIntensityRepository = carbonIntensityRepository;
    }

    public async Task<List<DailyEnergyMixDto>> GetDailyEnergyMixAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var requestedDates = new HashSet<DateOnly>
        {
            today,
            today.AddDays(1),
            today.AddDays(2)
        };

        var from = today.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var to = from.AddDays(3);

        var response = await _carbonIntensityRepository.GetGenerationAsync(from, to);

        if (response is null || response.Data.Count == 0)
        {
            return [];
        }

        var result = response.Data
            .Where(x => requestedDates.Contains(DateOnly.FromDateTime(x.To)))
            .GroupBy(x => DateOnly.FromDateTime(x.To))
            .OrderBy(x => x.Key)
            .Select(CreateDailyEnergyMix)
            .ToList();

        return result;
    }

    private static DailyEnergyMixDto CreateDailyEnergyMix(IGrouping<DateOnly, GenerationDataDto> dayGroup)
    {
        var sources = dayGroup
            .SelectMany(x => x.GenerationMix)
            .GroupBy(x => x.Fuel, StringComparer.OrdinalIgnoreCase)
            .Select(x => new EnergySourceDto
            {
                Fuel = x.Key,
                Percentage = Math.Round(x.Average(y => y.Percentage), 2)
            })
            .OrderByDescending(x => x.Percentage)
            .ToList();

        var cleanEnergyPercentage = sources
            .Where(x => CleanEnergyCalculator.IsCleanEnergySource(x.Fuel))
            .Sum(x => x.Percentage);

        return new DailyEnergyMixDto
        {
            Date = dayGroup.Key,
            Sources = sources,
            CleanEnergyPercentage = Math.Round(cleanEnergyPercentage, 2)
        };
    }
}