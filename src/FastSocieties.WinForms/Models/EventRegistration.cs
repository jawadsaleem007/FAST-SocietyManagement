namespace FastSocieties.WinForms.Models;

public sealed class EventRegistration
{
    public int RegistrationId { get; set; }
    public int EventId { get; set; }
    public int UserId { get; set; }
    public string TicketCode { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; } = DateTime.Now;
}
