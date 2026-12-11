using Telemetry.Api.Application.DTOs;
using Telemetry.Api.Application.Services;
using Telemetry.Api.Domain.Models;

namespace Telemetry.Api.UnitTests.Application.Services;

public class StatisticsQueryCalculatorTests
{
    [Test]
    public async Task SuccessRate_IgnoresUnknownAndSystemExitResults()
    {
        await Assert.That(StatisticsQueryCalculator.SuccessRate(8, 2)).IsEqualTo(80d);
        await Assert.That(StatisticsQueryCalculator.SuccessRate(0, 0)).IsEqualTo(0d);
    }

    [Test]
    public async Task Overview_CountsDistinctUsersAcrossDays()
    {
        CommandUsageDaily[] commands =
        [
            Command("ext-a", "cmd-a", "alice", 2026, 11, 1, executions: 5, success: 5),
            Command("ext-a", "cmd-a", "alice", 2026, 11, 2, executions: 3, success: 3),
            Command("ext-b", "cmd-b", "bob", 2026, 11, 1, executions: 2, success: 1, error: 1)
        ];

        StatisticsOverviewDto overview = StatisticsQueryCalculator.Overview(commands, []);

        await Assert.That(overview.TotalCommandExecutions).IsEqualTo(10);
        await Assert.That(overview.ActiveUsers).IsEqualTo(2);
        await Assert.That(overview.ActiveExtensions).IsEqualTo(2);
        await Assert.That(overview.UniqueCommands).IsEqualTo(2);
        await Assert.That(overview.SuccessCount).IsEqualTo(9);
        await Assert.That(overview.ErrorCount).IsEqualTo(1);
    }

    [Test]
    public async Task Extensions_SupportsSearchSortAndPaging()
    {
        CommandUsageDaily[] commands =
        [
            Command("bim-tools", "cmd-1", "alice", 2026, 11, 1, executions: 10, success: 9, error: 1),
            Command("family-manager", "cmd-2", "bob", 2026, 11, 1, executions: 4, success: 4),
            Command("sheet-generator", "cmd-3", "carol", 2026, 11, 1, executions: 7, success: 5, error: 2)
        ];

        PagedResultDto<ExtensionRankingDto> page = StatisticsQueryCalculator.Extensions(commands,
            new StatisticsPagingQuery {Page = 1, PageSize = 2, Search = "sheet", SortBy = "executions"});

        await Assert.That(page.TotalCount).IsEqualTo(1);
        await Assert.That(page.Items.Count).IsEqualTo(1);
        ExtensionRankingDto row = page.Items.Single();
        await Assert.That(row.ExtensionId).IsEqualTo("sheet-generator");
        await Assert.That(row.SuccessRate).IsEqualTo(StatisticsQueryCalculator.SuccessRate(5, 2));
    }

    [Test]
    public async Task CommandDetail_ReturnsNullWhenMissing()
    {
        await Assert.That(StatisticsQueryCalculator.CommandDetail("missing", [])).IsNull();
    }

    [Test]
    public async Task Events_IncludeLastActivity()
    {
        EventUsageDaily[] events =
        [
            Event("DocumentOpened", "alice", 2026, 11, 1, count: 3, lastDay: 1),
            Event("DocumentOpened", "bob", 2026, 11, 3, count: 2, lastDay: 3)
        ];

        EventStatisticsDto row = StatisticsQueryCalculator.Events(events).Single();

        await Assert.That(row.EventCount).IsEqualTo(5);
        await Assert.That(row.UniqueUsers).IsEqualTo(2);
        await Assert.That(row.LastActivityUtc).IsEqualTo(new DateTime(2026, 11, 3, 12, 0, 0, DateTimeKind.Utc));
    }

    private static CommandUsageDaily Command(
        string extensionId,
        string commandId,
        string username,
        int year,
        int month,
        int day,
        long executions,
        long success = 0,
        long error = 0,
        long systemExit = 0,
        long unknown = 0)
    {
        DateTime date = new(year, month, day, 0, 0, 0, DateTimeKind.Utc);
        return new CommandUsageDaily
        {
            Id = Guid.NewGuid(),
            DateUtc = date,
            Username = username,
            ExtensionId = extensionId,
            CommandId = commandId,
            CommandName = commandId,
            RevitVersion = "2025",
            ExecutionCount = executions,
            SuccessCount = success,
            ErrorCount = error,
            SystemExitCount = systemExit,
            UnknownCount = unknown,
            LastExecutionUtc = date.AddHours(12)
        };
    }

    private static EventUsageDaily Event(
        string eventType,
        string username,
        int year,
        int month,
        int day,
        long count,
        int lastDay)
    {
        return new EventUsageDaily
        {
            Id = Guid.NewGuid(),
            DateUtc = new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Utc),
            Username = username,
            EventType = eventType,
            RevitVersion = "2025",
            EventCount = count,
            CancelCount = 0,
            LastEventUtc = new DateTime(year, month, lastDay, 12, 0, 0, DateTimeKind.Utc)
        };
    }
}
