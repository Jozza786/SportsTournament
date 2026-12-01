using Microsoft.EntityFrameworkCore;

namespace SportsTournament.Data;

/// <summary>
/// Q2: the EF Core DbContext (Code First). It exposes one DbSet per entity and
/// configures primary keys, foreign keys, navigation properties, string
/// lengths and delete behaviour with the Fluent API.
///
/// The app reaches SQL Server through the connection string named
/// "SportsTournamentDb" in appsettings.json (see Program.cs).
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // ----- Q2: DbSet properties (one per entity) -----
    public DbSet<Tournament> Tournaments => Set<Tournament>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Match> Matches => Set<Match>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ----- Tournament: 1 -> many Teams, 1 -> many Matches -----
        modelBuilder.Entity<Tournament>(entity =>
        {
            entity.HasKey(t => t.TournamentId);
            entity.Property(t => t.Title).HasMaxLength(100).IsRequired();
            entity.Property(t => t.Sport).HasMaxLength(50).IsRequired();
            entity.Property(t => t.Status).HasMaxLength(20).IsRequired();

            entity.HasMany(t => t.Teams)
                  .WithOne(t => t.Tournament)
                  .HasForeignKey(t => t.TournamentId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(t => t.Matches)
                  .WithOne(m => m.Tournament)
                  .HasForeignKey(m => m.TournamentId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ----- Team: belongs to 1 Tournament, has many Players -----
        modelBuilder.Entity<Team>(entity =>
        {
            entity.HasKey(t => t.TeamId);
            entity.Property(t => t.Name).HasMaxLength(100).IsRequired();
            entity.Property(t => t.City).HasMaxLength(80).IsRequired();
            entity.Property(t => t.Coach).HasMaxLength(100).IsRequired();

            entity.HasMany(t => t.Players)
                  .WithOne(p => p.Team)
                  .HasForeignKey(p => p.TeamId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ----- Player: belongs to 1 Team; jersey number unique per team -----
        modelBuilder.Entity<Player>(entity =>
        {
            entity.HasKey(p => p.PlayerId);
            entity.Property(p => p.FullName).HasMaxLength(100).IsRequired();
            entity.Property(p => p.Position).HasMaxLength(50).IsRequired();

            entity.HasOne(p => p.Team)
                  .WithMany(t => t.Players)
                  .HasForeignKey(p => p.TeamId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(p => new { p.TeamId, p.JerseyNumber }).IsUnique();
        });

        // ----- Match: 1 Tournament, 2 Teams (home / away) -----
        // The two team relationships use Restrict so a team that still has
        // fixtures cannot be deleted (SQL Server would otherwise report
        // multiple cascade paths). The service layer turns this into a
        // friendly validation message instead.
        modelBuilder.Entity<Match>(entity =>
        {
            entity.HasKey(m => m.MatchId);
            entity.Property(m => m.Venue).HasMaxLength(120).IsRequired();
            entity.Property(m => m.Status).HasMaxLength(20).IsRequired();

            entity.HasOne(m => m.Tournament)
                  .WithMany(t => t.Matches)
                  .HasForeignKey(m => m.TournamentId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(m => m.HomeTeam)
                  .WithMany(t => t.HomeMatches)
                  .HasForeignKey(m => m.HomeTeamId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.AwayTeam)
                  .WithMany(t => t.AwayMatches)
                  .HasForeignKey(m => m.AwayTeamId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
