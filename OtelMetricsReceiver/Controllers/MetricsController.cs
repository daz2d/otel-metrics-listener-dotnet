using Microsoft.AspNetCore.Mvc;
using OtelMetricsReceiver.Models;
using OtelMetricsReceiver.Services;

namespace OtelMetricsReceiver.Controllers;

[ApiController]
[Route("v1")]
public class MetricsController : ControllerBase
{
    private readonly MetricsDisplayService _displayService;
    private readonly ILogger<MetricsController> _logger;

    public MetricsController(MetricsDisplayService displayService, ILogger<MetricsController> logger)
    {
        _displayService = displayService;
        _logger = logger;
    }

    [HttpPost("metrics")]
    public IActionResult ReceiveMetrics([FromBody] OtlpMetricsRequest request)
    {
        try
        {
            _displayService.DisplayMetrics(request);
            return Ok(new { status = "ok" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing metrics");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new { status = "healthy" });
    }
}
