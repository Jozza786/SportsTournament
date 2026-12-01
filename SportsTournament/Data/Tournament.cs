using System.ComponentModel.DataAnnotations;

namespace SportsTournament.Data;

/// <summary>
/// Q2 entity: a sports tournament (e.g. "CS-284L Premier League").
/// One tournament has many registered teams and many matches.
/// </summary>
[TournamentDateRange]
public class Tournament
{
    /// <summary>Primary key.</summary>
    public int TournamentId { get; set; }

    [Required(ErrorMessage = "Tournament title is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Title must be 3-100 characters long.")]
    [Display(Name = "Tournament Title")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sport is required.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Sport must be 3-50 characters long.")]
    public string Sport { get; set; } = "Football";

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Start Date")]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "End Date")]
    public DateTime EndDate { get; set; } = DateTime.Today.AddMonths(1);

    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "Upcoming";   // Upcoming / Ongoing / Completed

    // ----- Navigation properties (Q2 relationships) -----

    /// <summary>Teams registered for this tournament (1-to-many).</summary>
    public ICollection<Team> Teams { get; set; } = new List<Team>();

    /// <summary>Fixtures that belong to this tournament (1-to-many).</summary>
    public ICollection<Match> Matches { get; set; } = new List<Match>();
}
