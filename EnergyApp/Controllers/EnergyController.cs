using IBLL;
using Microsoft.AspNetCore.Mvc;

namespace EnergyApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnergyController : ControllerBase
{
    private readonly IEnergyMixService _energyMixService;
    private readonly IChargingService _chargingService;

    public EnergyController(
        IEnergyMixService energyMixService,
        IChargingService chargingService)
    {
        _energyMixService = energyMixService;
        _chargingService = chargingService;
    }

    [HttpGet("mix")]
    public async Task<IActionResult> GetEnergyMix()
    {
        var result = await _energyMixService.GetDailyEnergyMixAsync();

        return Ok(result);
    }

    [HttpGet("charging-window")]
    public async Task<IActionResult> GetBestChargingWindow([FromQuery] int hours)
    {
        try
        {
            var result = await _chargingService.FindBestChargingWindowAsync(hours);

            return Ok(result);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
        catch (InvalidOperationException exception)
        {
            return NotFound(new
            {
                message = exception.Message
            });
        }
    }
}