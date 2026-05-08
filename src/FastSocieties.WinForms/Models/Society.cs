namespace FastSocieties.WinForms.Models;

public sealed class Society
{
    public int SocietyId { get; set; }
    public string SocietyName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? HeadUserId { get; set; }
    public SocietyStatus Status { get; set; } = SocietyStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
