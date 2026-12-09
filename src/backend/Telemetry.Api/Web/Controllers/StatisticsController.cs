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

    /// <summary>Returns command result counters.</summary>
    [HttpGet("commands/results")]
    public Task<CommandResultStatisticsDto> CommandResults(
        [FromQuery] StatisticsQueryFilter filter)
    {
        return _service.GetCommandResultsAsync(filter, HttpContext.RequestAborted);
    }

    /// <summary>Returns a page of command rankings with search and sorting.</summary>
    [HttpGet("commands")]
    public Task<PagedResultDto<CommandRankingDto>> Commands(
        [FromQuery] StatisticsQueryFilter filter,
        [FromQuery] StatisticsPagingQuery paging)
    {
        return _service.GetCommandsAsync(filter, paging, HttpContext.RequestAborted);
    }

    /// <summary>Returns detailed statistics for one command.</summary>
    [HttpGet("commands/{commandId}")]
    public async Task<ActionResult<CommandDetailDto>> CommandDetail(
        string commandId,
        [FromQuery] StatisticsQueryFilter filter)
    {
        CommandDetailDto? detail =
            await _service.GetCommandDetailAsync(commandId, filter, HttpContext.RequestAborted);
        return detail is null ? NotFound() : detail;
    }

    /// <summary>Returns the most-used extensions.</summary>
    [HttpGet("extensions/top")]
    public Task<IReadOnlyCollection<StatisticsValueDto>> TopExtensions(
        [FromQuery] StatisticsQueryFilter filter,
        [FromQuery] int limit = 20)
    {
        return _service.GetTopExtensionsAsync(filter, SafeLimit(limit), HttpContext.RequestAborted);
    }

    /// <summary>Returns a page of extension rankings with search and sorting.</summary>
    [HttpGet("extensions")]
    public Task<PagedResultDto<ExtensionRankingDto>> Extensions(
        [FromQuery] StatisticsQueryFilter filter,
        [FromQuery] StatisticsPagingQuery paging)
    {
        return _service.GetExtensionsAsync(filter, paging, HttpContext.RequestAborted);
    }

    /// <summary>Returns detailed statistics for one extension.</summary>
    [HttpGet("extensions/{extensionId}")]
    public async Task<ActionResult<ExtensionDetailDto>> ExtensionDetail(
        string extensionId,
        [FromQuery] StatisticsQueryFilter filter)
    {
        ExtensionDetailDto? detail =
            await _service.GetExtensionDetailAsync(extensionId, filter, HttpContext.RequestAborted);
        return detail is null ? NotFound() : detail;
    }

    /// <summary>Returns users with the most command executions.</summary>
    [HttpGet("users/top")]
    public Task<IReadOnlyCollection<StatisticsValueDto>> TopUsers(
        [FromQuery] StatisticsQueryFilter filter,
        [FromQuery] int limit = 20)
    {
        return _service.GetTopUsersAsync(filter, SafeLimit(limit), HttpContext.RequestAborted);
    }

    /// <summary>Returns a page of user rankings with search and sorting.</summary>
    [HttpGet("users")]
    public Task<PagedResultDto<UserRankingDto>> Users(
        [FromQuery] StatisticsQueryFilter filter,
        [FromQuery] StatisticsPagingQuery paging)
    {
        return _service.GetUsersAsync(filter, paging, HttpContext.RequestAborted);
    }

    /// <summary>Returns detailed statistics for one user.</summary>
    [HttpGet("users/{username}")]
    public async Task<ActionResult<UserDetailDto>> UserDetail(
        string username,
        [FromQuery] StatisticsQueryFilter filter)
    {
        UserDetailDto? detail = await _service.GetUserDetailAsync(username, filter, HttpContext.RequestAborted);
        return detail is null ? NotFound() : detail;
    }

    /// <summary>Returns daily command execution trends.</summary>
    [HttpGet("trend")]
    public Task<IReadOnlyCollection<StatisticsTrendDto>> Trend(
        [FromQuery] StatisticsQueryFilter filter)
    {
        return _service.GetTrendAsync(filter, HttpContext.RequestAborted);
    }

    /// <summary>Returns aggregated Revit event statistics.</summary>
    [HttpGet("events")]
    public Task<IReadOnlyCollection<EventStatisticsDto>> Events(
        [FromQuery] StatisticsQueryFilter filter)
    {
        return _service.GetEventsAsync(filter, HttpContext.RequestAborted);
    }

    /// <summary>Returns daily Revit event trends.</summary>
    [HttpGet("events/trend")]
    public Task<IReadOnlyCollection<StatisticsTrendDto>> EventTrend(
        [FromQuery] StatisticsQueryFilter filter)
    {
        return _service.GetEventTrendAsync(filter, HttpContext.RequestAborted);
    }

    /// <summary>Returns Revit event totals grouped by Revit version.</summary>
    [HttpGet("events/revit-versions")]
    public Task<IReadOnlyCollection<RevitVersionStatisticsDto>> EventRevitVersions(
        [FromQuery] StatisticsQueryFilter filter)
    {
        return _service.GetEventRevitVersionsAsync(filter, HttpContext.RequestAborted);
    }

    /// <summary>Returns command execution totals grouped by Revit version.</summary>
    [HttpGet("revit-versions")]
    public Task<IReadOnlyCollection<RevitVersionStatisticsDto>> RevitVersions(
        [FromQuery] StatisticsQueryFilter filter)
    {
        return _service.GetRevitVersionsAsync(filter, HttpContext.RequestAborted);
    }

    /// <summary>Returns distinct values available for UI filters.</summary>
    [HttpGet("filter-options")]
    public Task<StatisticsFilterOptionsDto> FilterOptions(
        [FromQuery] StatisticsQueryFilter filter)
    {
        return _service.GetFilterOptionsAsync(filter, HttpContext.RequestAborted);
    }

    private static int SafeLimit(int limit)
    {
        return Math.Clamp(limit, 1, 100);
    }
}
