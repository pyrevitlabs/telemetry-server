namespace Telemetry.Api.Application.Services;

internal static class StatisticsUsername
{
    public static string Normalize(string? username)
    {
        return string.IsNullOrWhiteSpace(username) ? "unknown" : username.Trim().ToLowerInvariant();
    }
}
