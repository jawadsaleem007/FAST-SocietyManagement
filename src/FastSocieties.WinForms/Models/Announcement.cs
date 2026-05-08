namespace FastSocieties.WinForms.Models;

public sealed class Announcement
{
    public int AnnouncementId { get; set; }
    public int? SocietyId { get; set; }
    public int PostedByUserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTime PostedAt { get; set; } = DateTime.Now;
}
