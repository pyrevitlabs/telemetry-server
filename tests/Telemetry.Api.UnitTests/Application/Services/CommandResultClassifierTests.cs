using Telemetry.Api.Application.Services;

namespace Telemetry.Api.UnitTests.Application.Services;

public class CommandResultClassifierTests
{
    [Test]
    public async Task Classify_UsesKnownRevitResultCodes()
    {
        await Assert.That(CommandResultClassifier.Classify(0)).IsEqualTo(CommandResult.Success);
        await Assert.That(CommandResultClassifier.Classify(1)).IsEqualTo(CommandResult.Error);
        await Assert.That(CommandResultClassifier.Classify(2)).IsEqualTo(CommandResult.Cancel);
    }

    [Test]
    public async Task Classify_DoesNotTreatUnknownCodesAsErrors()
    {
        await Assert.That(CommandResultClassifier.Classify(-1)).IsEqualTo(CommandResult.Unknown);
        await Assert.That(CommandResultClassifier.Classify(99)).IsEqualTo(CommandResult.Unknown);
    }
}
