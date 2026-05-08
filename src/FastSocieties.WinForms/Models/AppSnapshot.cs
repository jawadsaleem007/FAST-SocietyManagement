namespace FastSocieties.WinForms.Models;

public sealed class AppSnapshot
{
    public IReadOnlyList<UserAccount> Users { get; init; } = [];
    public IReadOnlyList<Society> Societies { get; init; } = [];
    public IReadOnlyList<Membership> Memberships { get; init; } = [];
    public IReadOnlyList<SocietyEvent> Events { get; init; } = [];
    public IReadOnlyList<EventRegistration> Registrations { get; init; } = [];
    public IReadOnlyList<SocietyTask> Tasks { get; init; } = [];
    public IReadOnlyList<Announcement> Announcements { get; init; } = [];
}
