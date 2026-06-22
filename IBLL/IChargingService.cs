using DTO.Responses;

namespace IBLL;

public interface IChargingService
{
    Task<ChargingWindowResponseDto> FindBestChargingWindowAsync(int hours);
}