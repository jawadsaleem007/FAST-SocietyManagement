namespace FastSocieties.WinForms.Models;

public sealed class DashboardReport
{
    public int TotalStudents { get; init; }
    public int ActiveSocieties { get; init; }
    public int PendingSocieties { get; init; }
    public int PendingMemberships { get; init; }
    public int ApprovedEvents { get; init; }
    public int PendingEvents { get; init; }
    public int OpenTasks { get; init; }
    public int TicketCount { get; init; }
    public string MostActiveSociety { get; init; } = "N/A";
}
