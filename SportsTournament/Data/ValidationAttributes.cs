using System.ComponentModel.DataAnnotations;

namespace SportsTournament.Data;

/// <summary>
/// Q1 (validation): custom class-level rule used by the EditForm on the
/// Tournaments page - a tournament cannot end before it starts.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class TournamentDateRangeAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var tournament = (Tournament)validationContext.ObjectInstance;

        if (tournament.EndDate.Date < tournament.StartDate.Date)
        {
            return new ValidationResult(
                "End date must be on or after the start date.",
                new[] { nameof(Tournament.EndDate) });
        }

        return ValidationResult.Success;
    }
}
