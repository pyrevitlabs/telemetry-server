namespace Telemetry.Api.Application.Services;

/// <summary>Normalized command execution result.</summary>
public enum CommandResult
{
    /// <summary>The command completed successfully.</summary>
    Success,

    /// <summary>The command failed.</summary>
    Error,

    /// <summary>The command was cancelled.</summary>
    Cancel,

    /// <summary>The source result code is not recognized.</summary>
    Unknown
}

/// <summary>Maps source result codes to normalized result categories.</summary>
public static class CommandResultClassifier
{
    /// <summary>Classifies a source result code without treating unknown values as errors.</summary>
    public static CommandResult Classify(int resultCode)
    {
        return resultCode switch
        {
            0 => CommandResult.Success,
            1 => CommandResult.Error,
            2 => CommandResult.Cancel,
            _ => CommandResult.Unknown
        };
    }
}