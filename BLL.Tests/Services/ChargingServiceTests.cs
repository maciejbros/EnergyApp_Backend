using BLL.Services;
using BLL.Tests.Fakes;
using DTO.ExternalApi;

namespace BLL.Tests.Services;

public class ChargingServiceTests
{
    [Fact]
    public async Task FindBestChargingWindowAsync_ShouldReturnBestWindow()
    {
        var start = new DateTime(2026, 6, 22, 0, 0, 0, DateTimeKind.Utc);

        var response = new GenerationResponseDto
        {
            Data = new List<GenerationDataDto>
            {
                CreateInterval(start, 10),
                CreateInterval(start.AddMinutes(30), 20),

                CreateInterval(start.AddHours(1), 80),
                CreateInterval(start.AddHours(1).AddMinutes(30), 90),

                CreateInterval(start.AddHours(2), 30),
                CreateInterval(start.AddHours(2).AddMinutes(30), 40)
            }
        };

        var repository = new FakeCarbonIntensityRepository(response);
        var service = new ChargingService(repository);

        var result = await service.FindBestChargingWindowAsync(1);

        Assert.Equal(start.AddHours(1), result.Start);
        Assert.Equal(start.AddHours(2), result.End);
        Assert.Equal(85, result.AverageCleanEnergyPercentage);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    public async Task FindBestChargingWindowAsync_ShouldThrowException_WhenHoursAreInvalid(int hours)
    {
        var repository = new FakeCarbonIntensityRepository(new GenerationResponseDto());
        var service = new ChargingService(repository);

        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => service.FindBestChargingWindowAsync(hours));

        Assert.Contains("between 1 and 6", exception.Message);
    }

    private static GenerationDataDto CreateInterval(DateTime from, double cleanEnergyPercentage)
    {
        return new GenerationDataDto
        {
            From = from,
            To = from.AddMinutes(30),
            GenerationMix = new List<GenerationMixDto>
            {
                new() { Fuel = "wind", Percentage = cleanEnergyPercentage },
                new() { Fuel = "gas", Percentage = 100 - cleanEnergyPercentage }
            }
        };
    }
}