using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Telemetry.Api.Application.Interfaces;
using Telemetry.Api.Application.Options;
using Telemetry.Api.Application.Services;
using Telemetry.Api.Domain.Models;

namespace Telemetry.Api.UnitTests.Application.Services;

public class StatisticsProcessorTests
{
    [Test]
    public async Task ProcessHistoricalDay_FillsMissingEventsWithoutReplacingCompletedCommands()
    {
        DateTime day = new(2022, 1, 15, 0, 0, 0, DateTimeKind.Utc);
        CancellationToken cancellationToken = CancellationToken.None;
        Mock<ITelemetryStatisticsSource> source = new();
        source.Setup(item => item.ReadEventsAsync(day, day.AddDays(1), It.IsAny<int>(), cancellationToken))
            .Returns(AsyncEnumerable.Empty<EventRecord>());
        Mock<IStatisticsRepository> repository = new();
        Mock<IStatisticsJobStateRepository> state = new();
        state.Setup(item => item.GetAsync("command", day, cancellationToken))
            .ReturnsAsync(new StatisticsJobState
            {
                StatisticsType = "command",
                DateUtc = day,
                Status = "completed",
                AlgorithmVersion = "1"
            });
        state.Setup(item => item.TryStartAsync("event", day, "1", cancellationToken)).ReturnsAsync(true);
        StatisticsProcessor processor = new(source.Object, repository.Object, state.Object, new StatisticsAggregator(),
            Options.Create(new StatisticsOptions()), NullLogger<StatisticsProcessor>.Instance);

        await processor.ProcessDayAsync(day, cancellationToken, reprocessCompleted: false);

        state.Verify(item => item.TryStartAsync("command", day, It.IsAny<string>(), cancellationToken), Times.Never);
        repository.Verify(item => item.ReplaceEventUsageAsync(day,
            It.Is<IReadOnlyCollection<EventUsageDaily>>(rows => rows.Count == 0), cancellationToken), Times.Once);
        state.Verify(item => item.MarkCompletedAsync("event", day, It.IsAny<DateTime>(), cancellationToken),
            Times.Once);
    }
}
