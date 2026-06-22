using DTO.Responses;

namespace IBLL;

public interface IEnergyMixService
{
    Task<List<DailyEnergyMixDto>> GetDailyEnergyMixAsync();
}
