using System.ComponentModel.DataAnnotations;

namespace SportsTournament.Data;

/// <summary>
/// Q2 entity: a match fixture inside one tournament, between a home team and
/// an away team. Scores stay null until the result is entered on the
/// "Match Result Entry" page, which also flips Status to "Completed".
/// </summary>
public class Match
{
    /// <summary>Primary key.</summary>
    public int MatchId { get; set; }

    // ----- Foreign keys + navigations (Q2) -----

    /// <summary>Foreign key to the tournament this fixture belongs to.</summary>
    [Required(ErrorMessage = "Select a tournament.")]
    [Display(Name = "Tournament")]
    public int TournamentId { get; set; }

    public Tournament? Tournament { get; set; }

    /// <summary>Foreign key to the home team.</summary>
    [Required(ErrorMessage = "Select the home team.")]
    [Display(Name = "Home Team")]
    public int HomeTeamId { get; set; }

    public Team? HomeTeam { get; set; }

    /// <summary>Foreign key to the away team.</summary>
    [Required(ErrorMessage = "Select the away team.")]
    [Display(Name = "Away Team")]
    public int AwayTeamId { get; set; }

    public Team? AwayTeam { get; set; }

    // ----- Fixture details -----

    [Required(ErrorMessage = "Match date and time is required.")]
    [Display(Name = "Match Date & Time")]
    public DateTime MatchDateTime { get; set; } = DateTime.Today.AddDays(1).AddHours(16);

    [Required(ErrorMessage = "Venue is required.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "Venue must be 3-120 characters long.")]
    public string Venue { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "Scheduled";   // Scheduled / Completed

    // ----- Result (nullable until the match is played) -----

    [Range(0, 500, ErrorMessage = "Score must be between 0 and 500.")]
    [Display(Name = "Home Score")]
    public int? HomeScore { get; set; }

    [Range(0, 500, ErrorMessage = "Score must be between 0 and 500.")]
    [Display(Name = "Away Score")]
    public int? AwayScore { get; set; }
}
