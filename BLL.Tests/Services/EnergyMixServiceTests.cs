using BLL.Services;
using BLL.Tests.Fakes;
using DTO.ExternalApi;

namespace BLL.Tests.Services;

public class EnergyMixServiceTests
{
    [Fact]
    public async Task GetDailyEnergyMixAsync_ShouldReturnThreeDays()
    {
        var today = DateTime.UtcNow.Date;

        var response = new GenerationResponseDto
        {
            Data = new List<GenerationDataDto>
            {
                CreateInterval(today, 50, 30, 20),
                CreateInterval(today.AddMinutes(30), 40, 40, 20),

                CreateInterval(today.AddDays(1), 60, 20, 20),
                CreateInterval(today.AddDays(1).AddMinutes(30), 50, 30, 20),

                CreateInterval(today.AddDays(2), 70, 10, 20),
                CreateInterval(today.AddDays(2).AddMinutes(30), 60, 20, 20),

                CreateInterval(today.AddDays(3), 90, 5, 5)
            }
        };

        var repository = new FakeCarbonIntensityRepository(response);
        var service = new EnergyMixService(repository);

        var result = await service.GetDailyEnergyMixAsync();

        Assert.Equal(3, result.Count);
    }

    [Fact]
    public async Task GetDailyEnergyMixAsync_ShouldCalculateAverageSourcesAndCleanEnergy()
    {
        var today = DateTime.UtcNow.Date;

        var response = new GenerationResponseDto
        {
            Data = new List<GenerationDataDto>
            {
                CreateInterval(today, 50, 30, 20),
                CreateInterval(today.AddMinutes(30), 40, 40, 20)
            }
        };

        var repository = new FakeCarbonIntensityRepository(response);
        var service = new EnergyMixService(repository);

        var result = await service.GetDailyEnergyMixAsync();

        var day = result.First();

        var gas = day.Sources.First(x => x.Fuel == "gas");
        var wind = day.Sources.First(x => x.Fuel == "wind");
        var solar = day.Sources.First(x => x.Fuel == "solar");

        Assert.Equal(45, gas.Percentage);
        Assert.Equal(35, wind.Percentage);
        Assert.Equal(20, solar.Percentage);

        Assert.Equal(55, day.CleanEnergyPercentage);
    }

    private static GenerationDataDto CreateInterval(
        DateTime from,
        double gas,
        double wind,
        double solar)
    {
        return new GenerationDataDto
        {
            From = from,
            To = from.AddMinutes(30),
            GenerationMix = new List<GenerationMixDto>
            {
                new() { Fuel = "gas", Percentage = gas },
                new() { Fuel = "wind", Percentage = wind },
                new() { Fuel = "solar", Percentage = solar }
            }
        };
    }
}