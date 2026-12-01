namespace SportsTournament.Services.Scoring;

/// <summary>Outcome of one completed match for one team.</summary>
public enum MatchOutcome
{
    Win,
    Draw,
    Loss
}

/// <summary>
/// Q5 (OCP + LSP + DIP): the scoring rule is an ABSTRACTION.
/// - PointsTableService depends on this interface, never on a concrete rule (DIP).
/// - Adding a new points system (e.g. win = 2 points) means adding a new
///   implementation and registering it in Program.cs - no existing class
///   changes (open/closed principle).
/// - Any implementation can be substituted wherever the interface is used
///   (Liskov substitution principle).
/// </summary>
public interface IScoringRule
{
    /// <summary>Human-readable description shown on the Points Table page.</summary>
    string Name { get; }

    int PointsForWin { get; }
    int PointsForDraw { get; }
    int PointsForLoss { get; }

    int PointsFor(int goalsFor, int goalsAgainst);
    MatchOutcome GetOutcome(int goalsFor, int goalsAgainst);
}
