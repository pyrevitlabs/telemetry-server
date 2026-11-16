using Microsoft.AspNetCore.Mvc;
using Telemetry.Api.Application.DTOs;
using Telemetry.Api.Application.Interfaces;

namespace Telemetry.Api.Web.Controllers;

/// <summary>Exposes aggregated telemetry statistics.</summary>
[ApiController]
[ApiVersion("2")]
[Route("api/v{version:apiVersion}/statistics")]
public sealed class StatisticsController(IStatisticsQueryService service) : ControllerBase
{
    /// <summary>Returns the most-used commands.</summary>
    [HttpGet("commands/top")]
    public Task<IReadOnlyCollection<StatisticsValueDto>> TopCommands([FromQuery] StatisticsQueryFilter filter, [FromQuery] int limit = 20) => service.GetTopCommandsAsync(filter, SafeLimit(limit), HttpContext.RequestAborted);

    /// <summary>Returns the most-used extensions.</summary>
    [HttpGet("extensions/top")]
    public Task<IReadOnlyCollection<StatisticsValueDto>> TopExtensions([FromQuery] StatisticsQueryFilter filter, [FromQuery] int limit = 20) => service.GetTopExtensionsAsync(filter, SafeLimit(limit), HttpContext.RequestAborted);

    /// <summary>Returns users with the most command executions.</summary>
    [HttpGet("users/top")]
    public Task<IReadOnlyCollection<StatisticsValueDto>> TopUsers([FromQuery] StatisticsQueryFilter filter, [FromQuery] int limit = 20) => service.GetTopUsersAsync(filter, SafeLimit(limit), HttpContext.RequestAborted);

    /// <summary>Returns daily command execution trends.</summary>
    [HttpGet("trend")]
    public Task<IReadOnlyCollection<StatisticsTrendDto>> Trend([FromQuery] StatisticsQueryFilter filter) => service.GetTrendAsync(filter, HttpContext.RequestAborted);

    /// <summary>Returns command result counters.</summary>
    [HttpGet("commands/results")]
    public Task<CommandResultStatisticsDto> CommandResults([FromQuery] StatisticsQueryFilter filter) => service.GetCommandResultsAsync(filter, HttpContext.RequestAborted);

    /// <summary>Returns aggregated Revit event statistics.</summary>
    [HttpGet("events")]
    public Task<IReadOnlyCollection<EventStatisticsDto>> Events([FromQuery] StatisticsQueryFilter filter) => service.GetEventsAsync(filter, HttpContext.RequestAborted);

    private static int SafeLimit(int limit) => Math.Clamp(limit, 1, 100);
}
