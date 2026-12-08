using Telemetry.Api.Domain.Models;

namespace Telemetry.Api.UnitTests.Domain;

public class StatisticsModelTests
{
    [Test]
    public async Task CommandUsageDaily_ContainsBusinessKeyAndCounters()
    {
        DateTime date = new(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc);
        CommandUsageDaily model = new()
        {
            Id = Guid.NewGuid(),
            DateUtc = date,
            Username = "user",
            ExtensionId = "extension",
            CommandId = "command.id",
            CommandName = "Command",
            RevitVersion = "2026",
            ExecutionCount = 4,
            SuccessCount = 2,
            ErrorCount = 1,
            SystemExitCount = 1,
            UnknownCount = 0,
            LastExecutionUtc = date.AddHours(10)
        };

        await Assert.That(model.DateUtc.Kind).IsEqualTo(DateTimeKind.Utc);
        await Assert.That(model.ExecutionCount).IsEqualTo(
            model.SuccessCount + model.ErrorCount + model.SystemExitCount + model.UnknownCount);
        await Assert.That(model.CommandId).IsEqualTo("command.id");
    }

    [Test]
    public async Task EventUsageDaily_TracksCancellationSeparately()
    {
        EventUsageDaily model = new()
        {
            Id = Guid.NewGuid(),
            DateUtc = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc),
            Username = "user",
            EventType = "document-opened",
            RevitVersion = "2026",
            EventCount = 3,
            CancelCount = 1,
            LastEventUtc = new DateTime(2026, 1, 2, 12, 0, 0, DateTimeKind.Utc)
        };

        await Assert.That(model.EventCount).IsEqualTo(3);
        await Assert.That(model.CancelCount).IsEqualTo(1);
    }
}