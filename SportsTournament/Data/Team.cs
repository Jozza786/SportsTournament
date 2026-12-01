using System.ComponentModel.DataAnnotations;

namespace SportsTournament.Data;

/// <summary>
/// Q2 entity: a team registered in one tournament.
/// A team has many players and plays matches as the home or the away side.
/// </summary>
public class Team
{
    /// <summary>Primary key.</summary>
    public int TeamId { get; set; }

    [Required(ErrorMessage = "Team name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be 2-100 characters long.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "City must be 2-80 characters long.")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Coach / contact is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Coach / contact must be 2-100 characters long.")]
    [Display(Name = "Coach / Contact")]
    public string Coach { get; set; } = string.Empty;

    // ----- Foreign key + navigation (Q2) -----

    /// <summary>Foreign key to the tournament this team is registered in.</summary>
    [Required(ErrorMessage = "Select a tournament.")]
    [Display(Name = "Tournament")]
    public int TournamentId { get; set; }

    public Tournament? Tournament { get; set; }

    /// <summary>One-to-many: a team has many players.</summary>
    public ICollection<Player> Players { get; set; } = new List<Player>();

    /// <summary>Matches where this team is the home side.</summary>
    public ICollection<Match> HomeMatches { get; set; } = new List<Match>();

    /// <summary>Matches where this team is the away side.</summary>
    public ICollection<Match> AwayMatches { get; set; } = new List<Match>();
}
