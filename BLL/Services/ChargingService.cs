using BLL.Helpers;
using DTO.ExternalApi;
using DTO.Responses;
using IBLL;
using IDAL;

namespace BLL.Services;

public class ChargingService : IChargingService
{
    private readonly ICarbonIntensityRepository _carbonIntensityRepository;

    public ChargingService(ICarbonIntensityRepository carbonIntensityRepository)
    {
        _carbonIntensityRepository = carbonIntensityRepository;
    }

    public async Task<ChargingWindowResponseDto> FindBestChargingWindowAsync(int hours)
    {
        if (hours < 1 || hours > 6)
        {
            throw new ArgumentException("Charging window must be between 1 and 6 hours.", nameof(hours));
        }

        var from = RoundUpToNextHalfHour(DateTime.UtcNow);
        var to = from.AddDays(2);

        var response = await _carbonIntensityRepository.GetGenerationAsync(from, to);

        if (response is null || response.Data.Count == 0)
        {
            throw new InvalidOperationException("No generation data available.");
        }

        var intervals = response.Data
            .OrderBy(x => x.From)
            .ToList();

        var requiredIntervalsCount = hours * 2;

        if (intervals.Count < requiredIntervalsCount)
        {
            throw new InvalidOperationException("Not enough generation data to calculate charging window.");
        }

        var cleanEnergyPercentages = intervals
            .Select(x => CleanEnergyCalculator.CalculateCleanEnergyPercentage(x.GenerationMix))
            .ToList();

        var bestStartIndex = 0;
        var bestAverage = double.MinValue;

        for (var i = 0; i <= cleanEnergyPercentages.Count - requiredIntervalsCount; i++)
        {
            var windowAverage = cleanEnergyPercentages
                .Skip(i)
                .Take(requiredIntervalsCount)
                .Average();

            if (windowAverage > bestAverage)
            {
                bestAverage = windowAverage;
                bestStartIndex = i;
            }
        }

        var bestEndIndex = bestStartIndex + requiredIntervalsCount - 1;

        return new ChargingWindowResponseDto
        {
            Start = intervals[bestStartIndex].From,
            End = intervals[bestEndIndex].To,
            AverageCleanEnergyPercentage = Math.Round(bestAverage, 2)
        };
    }

    private static DateTime RoundUpToNextHalfHour(DateTime dateTime)
    {
        var utcDateTime = dateTime.ToUniversalTime();

        if (utcDateTime.Minute == 0 || utcDateTime.Minute == 30)
        {
            return new DateTime(
                utcDateTime.Year,
                utcDateTime.Month,
                utcDateTime.Day,
                utcDateTime.Hour,
                utcDateTime.Minute,
                0,
                DateTimeKind.Utc);
        }

        if (utcDateTime.Minute < 30)
        {
            return new DateTime(
                utcDateTime.Year,
                utcDateTime.Month,
                utcDateTime.Day,
                utcDateTime.Hour,
                30,
                0,
                DateTimeKind.Utc);
        }

        return new DateTime(
            utcDateTime.Year,
            utcDateTime.Month,
            utcDateTime.Day,
            utcDateTime.Hour,
            0,
            0,
            DateTimeKind.Utc).AddHours(1);
    }
}