using Microsoft.AspNetCore.Mvc;
using Telemetry.Api.Application.DTOs;
using Telemetry.Api.Application.Interfaces;

namespace Telemetry.Api.Web.Controllers;

[ApiController]
[ApiVersion("2")]
[Route("api/v{version:apiVersion}/statistics")]
public sealed class StatisticsController(IStatisticsQueryService service) : ControllerBase
{
    [HttpGet("commands/top")]
    public Task<IReadOnlyCollection<StatisticsValueDto>> TopCommands([FromQuery] StatisticsQueryFilter filter, [FromQuery] int limit = 20) => service.GetTopCommandsAsync(filter, SafeLimit(limit), HttpContext.RequestAborted);

    [HttpGet("extensions/top")]
    public Task<IReadOnlyCollection<StatisticsValueDto>> TopExtensions([FromQuery] StatisticsQueryFilter filter, [FromQuery] int limit = 20) => service.GetTopExtensionsAsync(filter, SafeLimit(limit), HttpContext.RequestAborted);

    [HttpGet("users/top")]
    public Task<IReadOnlyCollection<StatisticsValueDto>> TopUsers([FromQuery] StatisticsQueryFilter filter, [FromQuery] int limit = 20) => service.GetTopUsersAsync(filter, SafeLimit(limit), HttpContext.RequestAborted);

    [HttpGet("trend")]
    public Task<IReadOnlyCollection<StatisticsTrendDto>> Trend([FromQuery] StatisticsQueryFilter filter) => service.GetTrendAsync(filter, HttpContext.RequestAborted);

    [HttpGet("commands/results")]
    public Task<CommandResultStatisticsDto> CommandResults([FromQuery] StatisticsQueryFilter filter) => service.GetCommandResultsAsync(filter, HttpContext.RequestAborted);

    [HttpGet("events")]
    public Task<IReadOnlyCollection<EventStatisticsDto>> Events([FromQuery] StatisticsQueryFilter filter) => service.GetEventsAsync(filter, HttpContext.RequestAborted);

    private static int SafeLimit(int limit) => Math.Clamp(limit, 1, 100);
}
