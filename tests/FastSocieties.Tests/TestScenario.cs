using FastSocieties.WinForms.Data;
using FastSocieties.WinForms.Models;
using FastSocieties.WinForms.Services;

namespace FastSocieties.Tests;

internal sealed class TestScenario : IDisposable
{
    private TestScenario(string directoryPath)
    {
        DirectoryPath = directoryPath;
        Repository = new InMemorySocietyRepository(Path.Combine(directoryPath, "data.json"));
        Service = new SocietyManagementService(Repository);
    }

    public string DirectoryPath { get; }
    public InMemorySocietyRepository Repository { get; }
    public SocietyManagementService Service { get; }

    public UserAccount Admin => UserByEmail("admin@fast.edu.pk");
    public UserAccount Head => UserByEmail("head@fast.edu.pk");
    public UserAccount Student => UserByEmail("student@fast.edu.pk");
    public UserAccount Volunteer => UserByEmail("volunteer@fast.edu.pk");
    public Society DevelopersClub => SocietyByName("Developers Club");
    public Society GamingSociety => SocietyByName("Gaming Society");
    public SocietyEvent GitWorkshop => EventByTitle("Git and GitHub Workshop");

    public static TestScenario Create()
    {
        var directoryPath = Path.Combine(Path.GetTempPath(), "FastSocieties.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directoryPath);
        return new TestScenario(directoryPath);
    }

    public void Dispose()
    {
        try
        {
            Directory.Delete(DirectoryPath, recursive: true);
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }

    private UserAccount UserByEmail(string email)
    {
        return Repository.GetUsers().Single(user => user.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
    }

    private Society SocietyByName(string societyName)
    {
        return Repository.GetSocieties().Single(society => society.SocietyName == societyName);
    }

    private SocietyEvent EventByTitle(string title)
    {
        return Repository.GetEvents().Single(societyEvent => societyEvent.Title == title);
    }
}