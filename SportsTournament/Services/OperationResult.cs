namespace SportsTournament.Services;

/// <summary>
/// Simple result object returned by services so business-rule errors reach the
/// UI as a friendly message instead of an exception.
/// </summary>
public record OperationResult(bool Success, string? Error = null)
{
    public static OperationResult Ok() => new(true);
    public static OperationResult Fail(string error) => new(false, error);
}
