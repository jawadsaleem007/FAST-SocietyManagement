namespace FastSocieties.WinForms.Models;

public sealed class SocietyTask
{
    public int TaskId { get; set; }
    public int SocietyId { get; set; }
    public int AssignedToUserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime DueDate { get; set; } = DateTime.Now.AddDays(3);
    public SocietyTaskStatus Status { get; set; } = SocietyTaskStatus.Open;
    public DateTime AssignedAt { get; set; } = DateTime.Now;
}
