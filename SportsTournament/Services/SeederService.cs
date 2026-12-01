using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SportsTournament.Data;

namespace SportsTournament.Services;

/// <summary>
/// Q2/Q3: applies EF Core migrations and inserts demo data the first time the
/// app runs, so the database is "successfully updated" and every page has
/// something to show. This is an infrastructure/bootstrap component, so it is
/// allowed to use the DbContext factory directly (all other classes go
/// through repositories).
/// </summary>
public interface ISeederService
{
    Task SeedAsync();
}

public class SeederService : ISeederService
{
    private readonly IDbContextFactory<ApplicationDbContext> _factory;
    private readonly ILogger<SeederService> _logger;

    public SeederService(IDbContextFactory<ApplicationDbContext> factory, ILogger<SeederService> logger)
    {
        _factory = factory;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();

        // Q2: create the database from the migration files (InitialCreate).
        await db.Database.MigrateAsync();

        if (await db.Tournaments.AnyAsync())
        {
            _logger.LogInformation("Database already contains data - seeding skipped.");
            return;
        }

        await db.AddRangeAsync(BuildDemoData());
        await db.SaveChangesAsync();
        _logger.LogInformation("Demo data seeded successfully.");
    }

    private static object[] BuildDemoData()
    {
        // ----- Tournament 1: football league (Ongoing) -----
        var league = new Tournament
        {
            Title = "CS-284L Premier League",
            Sport = "Football",
            StartDate = new DateTime(2026, 11, 5),
            EndDate = new DateTime(2026, 12, 10),
            Status = "Ongoing"
        };

        var isb = new Team { Name = "Islamabad FC", City = "Islamabad", Coach = "Kamran Ali", Tournament = league };
        var lhr = new Team { Name = "Lahore Lions", City = "Lahore", Coach = "Bilal Ahmed", Tournament = league };
        var khi = new Team { Name = "Karachi Kings", City = "Karachi", Coach = "Usman Tariq", Tournament = league };
        var psh = new Team { Name = "Peshawar Panthers", City = "Peshawar", Coach = "Adnan Khan", Tournament = league };
        var qta = new Team { Name = "Quetta Falcons", City = "Quetta", Coach = "Hamza Sheikh", Tournament = league };
        var mul = new Team { Name = "Multan Strikers", City = "Multan", Coach = "Junaid Iqbal", Tournament = league };

        var squadIsb = BuildSquad(isb, "Ahmed Raza", "Ali Hassan", "Saad Qureshi", "Bilal Nawaz", "Umar Farooq");
        var squadLhr = BuildSquad(lhr, "Hamid Khan", "Zain Abbas", "Faisal Mehmood", "Arsalan Butt", "Noor Malik");
        var squadKhi = BuildSquad(khi, "Rehan Siddiqui", "Talha Amjad", "Shahzad Ali", "Imran Baig", "Waleed Raza");
        var squadPsh = BuildSquad(psh, "Yasir Afridi", "Danish Khalil", "Rohail Shah", "Mubashir Zaman", "Adil Wazir");
        var squadQta = BuildSquad(qta, "Naveed Kakar", "Samiullah", "Kamran Dost", "Bilal Achakzai", "Omar Luni");
        var squadMul = BuildSquad(mul, "Tariq Jamil", "Haris Sohail", "Ahsan Raza", "Zohaib Khan", "Faizan Gilani");

        var m1 = new Match { Tournament = league, HomeTeam = isb, AwayTeam = lhr,
            MatchDateTime = new DateTime(2026, 11, 8, 16, 0, 0), Venue = "Jinnah Sports Stadium, Islamabad",
            Status = "Completed", HomeScore = 3, AwayScore = 1 };
        var m2 = new Match { Tournament = league, HomeTeam = khi, AwayTeam = psh,
            MatchDateTime = new DateTime(2026, 11, 9, 16, 0, 0), Venue = "Peoples Sports Complex, Karachi",
            Status = "Completed", HomeScore = 2, AwayScore = 2 };
        var m3 = new Match { Tournament = league, HomeTeam = qta, AwayTeam = mul,
            MatchDateTime = new DateTime(2026, 11, 10, 15, 30, 0), Venue = "Ayoub Stadium, Quetta",
            Status = "Completed", HomeScore = 0, AwayScore = 2 };
        var m4 = new Match { Tournament = league, HomeTeam = isb, AwayTeam = khi,
            MatchDateTime = new DateTime(2026, 11, 12, 16, 0, 0), Venue = "Jinnah Sports Stadium, Islamabad",
            Status = "Completed", HomeScore = 1, AwayScore = 0 };
        var m5 = new Match { Tournament = league, HomeTeam = lhr, AwayTeam = qta,
            MatchDateTime = new DateTime(2026, 11, 13, 15, 0, 0), Venue = "Punjab Stadium, Lahore",
            Status = "Completed", HomeScore = 4, AwayScore = 2 };
        var m6 = new Match { Tournament = league, HomeTeam = psh, AwayTeam = mul,
            MatchDateTime = new DateTime(2026, 11, 14, 16, 0, 0), Venue = "Qayyum Stadium, Peshawar",
            Status = "Completed", HomeScore = 1, AwayScore = 1 };
        var m7 = new Match { Tournament = league, HomeTeam = isb, AwayTeam = lhr,
            MatchDateTime = new DateTime(2026, 11, 22, 16, 0, 0), Venue = "Jinnah Sports Stadium, Islamabad" };
        var m8 = new Match { Tournament = league, HomeTeam = khi, AwayTeam = qta,
            MatchDateTime = new DateTime(2026, 11, 23, 16, 0, 0), Venue = "Peoples Sports Complex, Karachi" };
        var m9 = new Match { Tournament = league, HomeTeam = psh, AwayTeam = isb,
            MatchDateTime = new DateTime(2026, 11, 25, 15, 30, 0), Venue = "Qayyum Stadium, Peshawar" };

        // ----- Tournament 2: cricket cup (Upcoming, no fixtures yet) -----
        var cup = new Tournament
        {
            Title = "Winter T20 Cup",
            Sport = "Cricket",
            StartDate = new DateTime(2026, 12, 15),
            EndDate = new DateTime(2027, 1, 5),
            Status = "Upcoming"
        };

        var rwp = new Team { Name = "Rawalpindi Rhinos", City = "Rawalpindi", Coach = "Sajid Mahmood", Tournament = cup };
        var abt = new Team { Name = "Abbottabad Hawks", City = "Abbottabad", Coach = "Nasir Ilyas", Tournament = cup };

        var squadRwp = BuildSquad(rwp, "Haseeb Tarar", "Shakeel Ahmed", "Moeen Aslam");
        var squadAbt = BuildSquad(abt, "Waqar Younus", "Ehsan Hafiz", "Taimoor Shah");

        return new object[]
        {
            league,
            isb, lhr, khi, psh, qta, mul,
            squadIsb[0], squadIsb[1], squadIsb[2], squadIsb[3], squadIsb[4],
            squadLhr[0], squadLhr[1], squadLhr[2], squadLhr[3], squadLhr[4],
            squadKhi[0], squadKhi[1], squadKhi[2], squadKhi[3], squadKhi[4],
            squadPsh[0], squadPsh[1], squadPsh[2], squadPsh[3], squadPsh[4],
            squadQta[0], squadQta[1], squadQta[2], squadQta[3], squadQta[4],
            squadMul[0], squadMul[1], squadMul[2], squadMul[3], squadMul[4],
            m1, m2, m3, m4, m5, m6, m7, m8, m9,
            cup, rwp, abt,
            squadRwp[0], squadRwp[1], squadRwp[2],
            squadAbt[0], squadAbt[1], squadAbt[2]
        };
    }

    private static Player[] BuildSquad(Team team, params string[] names)
    {
        var positions = new[] { "Goalkeeper", "Defender", "Midfielder", "Forward", "Midfielder", "Forward" };

        return names.Select((name, i) => new Player
        {
            FullName = name,
            JerseyNumber = i + 1,
            Position = positions[i % positions.Length],
            Team = team
        }).ToArray();
    }
}
