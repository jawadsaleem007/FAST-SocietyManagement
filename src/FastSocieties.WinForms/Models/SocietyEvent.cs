namespace FastSocieties.WinForms.Models;

public sealed class SocietyEvent
{
    public int EventId { get; set; }
    public int SocietyId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Venue { get; set; } = string.Empty;
    public DateTime StartsAt { get; set; } = DateTime.Now.AddDays(7);
    public int Capacity { get; set; } = 50;
    public SocietyEventStatus Status { get; set; } = SocietyEventStatus.PendingApproval;
    public int? ApprovedByAdminId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
