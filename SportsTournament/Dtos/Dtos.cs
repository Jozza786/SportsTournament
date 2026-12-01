namespace SportsTournament.Dtos;

// ---------------------------------------------------------------------------
// DTOs handed to the UI layer. Repositories project entities into these types
// with LINQ Select so Razor components never receive raw EF entities for
// listing/scenarios (Q5 layering). Records are immutable and compact.
// ---------------------------------------------------------------------------

/// <summary>One row of the Teams list (result of a LINQ Where + Select projection).</summary>
public record TeamListItem(
    int TeamId, string Name, string City, string Coach,
    string TournamentTitle, int PlayerCount, int TournamentId);

/// <summary>One row of the Players list.</summary>
public record PlayerListItem(
    int PlayerId, string FullName, int JerseyNumber, string Position, string TeamName, int TeamId);

/// <summary>One row of the Matches / fixtures list.</summary>
public record MatchListItem(
    int MatchId, DateTime MatchDateTime, string Venue, string Status,
    int? HomeScore, int? AwayScore, string HomeTeamName, string AwayTeamName,
    string TournamentTitle, int TournamentId, int HomeTeamId, int AwayTeamId);

/// <summary>Compact option for dropdown lists.</summary>
public record TournamentOption(int Id, string Label);

/// <summary>Compact option for team dropdown lists.</summary>
public record TeamOption(int TeamId, string Name);

/// <summary>Counts of matches per status, produced by a LINQ GroupBy query.</summary>
public record StatusCount(string Status, int Total);

/// <summary>Per-tournament summary row shown on the Dashboard.</summary>
public record TournamentOverviewRow(
    int TournamentId, string Title, string Sport, string Status,
    DateTime StartDate, DateTime EndDate, int TeamCount, int PlayedMatches);

/// <summary>One row of the points table, computed from completed matches.</summary>
public class PointsRow
{
    public int Position { get; set; }
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public int Played { get; set; }
    public int Won { get; set; }
    public int Drawn { get; set; }
    public int Lost { get; set; }
    public int GoalsFor { get; set; }
    public int GoalsAgainst { get; set; }
    public int GoalDifference { get; set; }
    public int Points { get; set; }
}

/// <summary>Filter + paging + sorting options for the fixtures list.</summary>
public class MatchFilter
{
    public int? TournamentId { get; set; }
    public string? Status { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public bool NewestFirst { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 8;
}

/// <summary>All numbers shown on the Dashboard.</summary>
public class DashboardStats
{
    public int TournamentCount { get; set; }
    public int TeamCount { get; set; }
    public int PlayerCount { get; set; }
    public int MatchCount { get; set; }
    public int CompletedMatchCount { get; set; }
    public List<StatusCount> StatusCounts { get; set; } = new();
    public List<TournamentOverviewRow> TournamentOverview { get; set; } = new();
    public List<MatchListItem> UpcomingFixtures { get; set; } = new();
    public List<MatchListItem> RecentResults { get; set; } = new();
}
