namespace DTO.Responses;

public class DailyEnergyMixDto
{
    public DateOnly Date { get; set; }

    public List<EnergySourceDto> Sources { get; set; } = [];

    public double CleanEnergyPercentage { get; set; }
}