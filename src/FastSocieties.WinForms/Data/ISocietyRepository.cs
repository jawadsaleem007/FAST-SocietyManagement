using FastSocieties.WinForms.Models;

namespace FastSocieties.WinForms.Data;

public interface ISocietyRepository
{
    IReadOnlyList<UserAccount> GetUsers();
    UserAccount AddUser(UserAccount user);
    void UpdateUser(UserAccount user);

    IReadOnlyList<Society> GetSocieties();
    Society AddSociety(Society society);
    void UpdateSociety(Society society);

    IReadOnlyList<Membership> GetMemberships();
    Membership AddMembership(Membership membership);
    void UpdateMembership(Membership membership);

    IReadOnlyList<SocietyEvent> GetEvents();
    SocietyEvent AddEvent(SocietyEvent societyEvent);
    void UpdateEvent(SocietyEvent societyEvent);

    IReadOnlyList<EventRegistration> GetRegistrations();
    EventRegistration AddRegistration(EventRegistration registration);

    IReadOnlyList<SocietyTask> GetTasks();
    SocietyTask AddTask(SocietyTask task);
    void UpdateTask(SocietyTask task);

    IReadOnlyList<Announcement> GetAnnouncements();
    Announcement AddAnnouncement(Announcement announcement);

    AppSnapshot GetSnapshot();
}
