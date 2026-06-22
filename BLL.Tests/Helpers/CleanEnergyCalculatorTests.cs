using BLL.Helpers;
using DTO.ExternalApi;

namespace BLL.Tests.Helpers;

public class CleanEnergyCalculatorTests
{
    [Fact]
    public void CalculateCleanEnergyPercentage_ShouldSumOnlyCleanEnergySources()
    {
        var generationMix = new List<GenerationMixDto>
        {
            new() { Fuel = "biomass", Percentage = 10 },
            new() { Fuel = "nuclear", Percentage = 20 },
            new() { Fuel = "hydro", Percentage = 5 },
            new() { Fuel = "wind", Percentage = 15 },
            new() { Fuel = "solar", Percentage = 10 },
            new() { Fuel = "gas", Percentage = 30 },
            new() { Fuel = "coal", Percentage = 10 }
        };

        var result = CleanEnergyCalculator.CalculateCleanEnergyPercentage(generationMix);

        Assert.Equal(60, result);
    }
}