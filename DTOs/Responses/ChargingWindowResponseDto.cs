namespace DTO.Responses;

public class ChargingWindowResponseDto
{
    public DateTime Start { get; set; }

    public DateTime End { get; set; }

    public double AverageCleanEnergyPercentage { get; set; }
}