using Telemetry.Api.Application.Services;

namespace Telemetry.Api.UnitTests.Application.Services;

public class CommandResultClassifierTests
{
    [Test]
    [Arguments(0, CommandResult.Success)]
    [Arguments(1, CommandResult.SystemExit)]
    [Arguments(2, CommandResult.Error)]
    [Arguments(3, CommandResult.Error)]
    [Arguments(4, CommandResult.Error)]
    [Arguments(5, CommandResult.Error)]
    [Arguments(6, CommandResult.Error)]
    [Arguments(7, CommandResult.Error)]
    [Arguments(8, CommandResult.Error)]
    [Arguments(9, CommandResult.Error)]
    [Arguments(10, CommandResult.Error)]
    [Arguments(11, CommandResult.Unknown)]
    [Arguments(12, CommandResult.Error)]
    [Arguments(13, CommandResult.Error)]
    [Arguments(14, CommandResult.Error)]
    public async Task Classify_UsesPyRevitExecutorResultCodes(int code, CommandResult expected)
    {
        await Assert.That(CommandResultClassifier.Classify(code)).IsEqualTo(expected);
    }

    [Test]
    public async Task Classify_DoesNotTreatUnknownCodesAsErrors()
    {
        await Assert.That(CommandResultClassifier.Classify(-1)).IsEqualTo(CommandResult.Unknown);
        await Assert.That(CommandResultClassifier.Classify(99)).IsEqualTo(CommandResult.Unknown);
    }
}