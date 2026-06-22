using DTO.ExternalApi;

namespace BLL.Helpers;

public static class CleanEnergyCalculator
{
    private static readonly HashSet<string> CleanEnergySources = new(StringComparer.OrdinalIgnoreCase)
    {
        "biomass",
        "nuclear",
        "hydro",
        "wind",
        "solar"
    };

    public static bool IsCleanEnergySource(string fuel)
    {
        return CleanEnergySources.Contains(fuel);
    }

    public static double CalculateCleanEnergyPercentage(IEnumerable<GenerationMixDto> generationMix)
    {
        return generationMix
            .Where(x => IsCleanEnergySource(x.Fuel))
            .Sum(x => x.Percentage);
    }
}