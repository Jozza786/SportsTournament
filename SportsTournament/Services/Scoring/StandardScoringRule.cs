namespace SportsTournament.Services.Scoring;

/// <summary>
/// Q5 (OCP/LSP): the standard football-style scoring rule stated in the lab
/// task - win = 3 points, draw = 1 point, loss = 0 points. Applied
/// consistently by the points table calculation in PointsTableService.
/// </summary>
public class StandardScoringRule : IScoringRule
{
    public string Name => "Win = 3 points, Draw = 1 point, Loss = 0 points";

    public int PointsForWin => 3;
    public int PointsForDraw => 1;
    public int PointsForLoss => 0;

    public int PointsFor(int goalsFor, int goalsAgainst)
        => GetOutcome(goalsFor, goalsAgainst) switch
        {
            MatchOutcome.Win => PointsForWin,
            MatchOutcome.Draw => PointsForDraw,
            _ => PointsForLoss
        };

    public MatchOutcome GetOutcome(int goalsFor, int goalsAgainst)
        => goalsFor > goalsAgainst ? MatchOutcome.Win
         : goalsFor == goalsAgainst ? MatchOutcome.Draw
         : MatchOutcome.Loss;
}
