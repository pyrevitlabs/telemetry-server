namespace Telemetry.Api.Application.Services;

public enum CommandResult
{
    Success,
    Error,
    Cancel,
    Unknown
}

public static class CommandResultClassifier
{
    public static CommandResult Classify(int resultCode) => resultCode switch
    {
        0 => CommandResult.Success,
        1 => CommandResult.Error,
        2 => CommandResult.Cancel,
        _ => CommandResult.Unknown
    };
}
