using Microsoft.AspNetCore.Mvc;
using Telemetry.Api.Application.DTOs;
using Telemetry.Api.Application.Interfaces;

namespace Telemetry.Api.Web.Controllers;

/// <summary>Exposes aggregated telemetry statistics.</summary>
[ApiController]
[ApiVersion("2")]
[Route("api/v{version:apiVersion}/statistics")]
public sealed class StatisticsController : ControllerBase
{
    private readonly IStatisticsQueryService _service;

    /// <summary>Exposes aggregated telemetry statistics.</summary>
    public StatisticsController(IStatisticsQueryService service)
    {
        _service = service;
    }

    /// <summary>Returns exact period-wide KPI values.</summary>
    [HttpGet("overview")]
    public Task<StatisticsOverviewDto> Overview([FromQuery] StatisticsQueryFilter filter)
    {
        return _service.GetOverviewAsync(filter, HttpContext.RequestAborted);
    }

    /// <summary>Returns the most-used commands.</summary>
    [HttpGet("commands/top")]
    public Task<IReadOnlyCollection<StatisticsValueDto>> TopCommands(
        [FromQuery] StatisticsQueryFilter filter,
        [FromQuery] int limit = 20)
    {
        return _service.GetTopCommandsAsync(filter, SafeLimit(limit), HttpContext.RequestAborted);
    }

    /// <summary>Returns the most-used extensions.</summary>
    [HttpGet("extensions/top")]
    public Task<IReadOnlyCollection<StatisticsValueDto>> TopExtensions(
        [FromQuery] StatisticsQueryFilter filter,
        [FromQuery] int limit = 20)
    {
        return _service.GetTopExtensionsAsync(filter, SafeLimit(limit), HttpContext.RequestAborted);
    }

    /// <summary>Returns users with the most command executions.</summary>
    [HttpGet("users/top")]
    public Task<IReadOnlyCollection<StatisticsValueDto>> TopUsers(
        [FromQuery] StatisticsQueryFilter filter,
        [FromQuery] int limit = 20)
    {
        return _service.GetTopUsersAsync(filter, SafeLimit(limit), HttpContext.RequestAborted);
    }

    /// <summary>Returns daily command execution trends.</summary>
    [HttpGet("trend")]
    public Task<IReadOnlyCollection<StatisticsTrendDto>> Trend(
        [FromQuery] StatisticsQueryFilter filter)
    {
        return _service.GetTrendAsync(filter, HttpContext.RequestAborted);
    }

    /// <summary>Returns command result counters.</summary>
    [HttpGet("commands/results")]
    public Task<CommandResultStatisticsDto> CommandResults(
        [FromQuery] StatisticsQueryFilter filter)
    {
        return _service.GetCommandResultsAsync(filter, HttpContext.RequestAborted);
    }

    /// <summary>Returns aggregated Revit event statistics.</summary>
    [HttpGet("events")]
    public Task<IReadOnlyCollection<EventStatisticsDto>> Events(
        [FromQuery] StatisticsQueryFilter filter)
    {
        return _service.GetEventsAsync(filter, HttpContext.RequestAborted);
    }

    private static int SafeLimit(int limit)
    {
        return Math.Clamp(limit, 1, 100);
    }
}
