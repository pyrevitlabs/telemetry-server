namespace Telemetry.Api.Application.Services;

/// <summary>Normalized command execution result.</summary>
public enum CommandResult
{
    /// <summary>The command completed successfully.</summary>
    Success,

    /// <summary>The command failed.</summary>
    Error,

    /// <summary>The script exited through SystemExit.</summary>
    SystemExit,

    /// <summary>The code is unrecognized or represents a deferred execution request.</summary>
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
            1 => CommandResult.SystemExit,
            >= 2 and <= 10 or >= 12 and <= 14 => CommandResult.Error,
            11 => CommandResult.Unknown,
            _ => CommandResult.Unknown
        };
    }
}