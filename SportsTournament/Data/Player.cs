using System.ComponentModel.DataAnnotations;

namespace SportsTournament.Data;

/// <summary>
/// Q2 entity: a player that belongs to exactly one team.
/// Jersey numbers are unique inside a team (unique index in the DbContext).
/// </summary>
public class Player
{
    /// <summary>Primary key.</summary>
    public int PlayerId { get; set; }

    [Required(ErrorMessage = "Player name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be 2-100 characters long.")]
    [Display(Name = "Player Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Jersey number is required.")]
    [Range(1, 99, ErrorMessage = "Jersey number must be between 1 and 99.")]
    [Display(Name = "Jersey Number")]
    public int JerseyNumber { get; set; }

    [Required(ErrorMessage = "Position is required.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Position must be 2-50 characters long.")]
    public string Position { get; set; } = "Forward";   // Goalkeeper, Defender, Midfielder, Forward, ...

    // ----- Foreign key + navigation (Q2) -----

    /// <summary>Foreign key to the team this player belongs to.</summary>
    [Required(ErrorMessage = "Select a team.")]
    [Display(Name = "Team")]
    public int TeamId { get; set; }

    public Team? Team { get; set; }
}
