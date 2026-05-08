using FastSocieties.WinForms.Models;
using FastSocieties.WinForms.Services;
using System.Text.Json;

namespace FastSocieties.WinForms.Data;

public sealed class InMemorySocietyRepository : ISocietyRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private readonly List<UserAccount> _users = [];
    private readonly List<Society> _societies = [];
    private readonly List<Membership> _memberships = [];
    private readonly List<SocietyEvent> _events = [];
    private readonly List<EventRegistration> _registrations = [];
    private readonly List<SocietyTask> _tasks = [];
    private readonly List<Announcement> _announcements = [];
    private readonly string _storagePath;
    private bool _saveEnabled;

    private int _nextUserId = 1;
    private int _nextSocietyId = 1;
    private int _nextMembershipId = 1;
    private int _nextEventId = 1;
    private int _nextRegistrationId = 1;
    private int _nextTaskId = 1;
    private int _nextAnnouncementId = 1;

    public InMemorySocietyRepository() : this(DefaultStoragePath())
    {
    }

    internal InMemorySocietyRepository(string storagePath)
    {
        _storagePath = storagePath;

        if (!Load())
        {
            Seed();
        }

        UpdateNextIds();
        _saveEnabled = true;
        SaveChanges();
    }

    public IReadOnlyList<UserAccount> GetUsers() => _users.ToList();

    public UserAccount AddUser(UserAccount user)
    {
        user.UserId = _nextUserId++;
        user.CreatedAt = DateTime.Now;
        _users.Add(user);
        SaveChanges();
        return user;
    }

    public void UpdateUser(UserAccount user)
    {
        var index = _users.FindIndex(item => item.UserId == user.UserId);
        if (index >= 0)
        {
            _users[index] = user;
            SaveChanges();
        }
    }

    public IReadOnlyList<Society> GetSocieties() => _societies.ToList();

    public Society AddSociety(Society society)
    {
        society.SocietyId = _nextSocietyId++;
        society.CreatedAt = DateTime.Now;
        _societies.Add(society);
        SaveChanges();
        return society;
    }

    public void UpdateSociety(Society society)
    {
        var index = _societies.FindIndex(item => item.SocietyId == society.SocietyId);
        if (index >= 0)
        {
            _societies[index] = society;
            SaveChanges();
        }
    }

    public IReadOnlyList<Membership> GetMemberships() => _memberships.ToList();

    public Membership AddMembership(Membership membership)
    {
        membership.MembershipId = _nextMembershipId++;
        membership.RequestedAt = DateTime.Now;
        _memberships.Add(membership);
        SaveChanges();
        return membership;
    }

    public void UpdateMembership(Membership membership)
    {
        var index = _memberships.FindIndex(item => item.MembershipId == membership.MembershipId);
        if (index >= 0)
        {
            _memberships[index] = membership;
            SaveChanges();
        }
    }

    public IReadOnlyList<SocietyEvent> GetEvents() => _events.ToList();

    public SocietyEvent AddEvent(SocietyEvent societyEvent)
    {
        societyEvent.EventId = _nextEventId++;
        societyEvent.CreatedAt = DateTime.Now;
        _events.Add(societyEvent);
        SaveChanges();
        return societyEvent;
    }

    public void UpdateEvent(SocietyEvent societyEvent)
    {
        var index = _events.FindIndex(item => item.EventId == societyEvent.EventId);
        if (index >= 0)
        {
            _events[index] = societyEvent;
            SaveChanges();
        }
    }

    public IReadOnlyList<EventRegistration> GetRegistrations() => _registrations.ToList();

    public EventRegistration AddRegistration(EventRegistration registration)
    {
        registration.RegistrationId = _nextRegistrationId++;
        registration.RegisteredAt = DateTime.Now;
        _registrations.Add(registration);
        SaveChanges();
        return registration;
    }

    public IReadOnlyList<SocietyTask> GetTasks() => _tasks.ToList();

    public SocietyTask AddTask(SocietyTask task)
    {
        task.TaskId = _nextTaskId++;
        task.AssignedAt = DateTime.Now;
        _tasks.Add(task);
        SaveChanges();
        return task;
    }

    public void UpdateTask(SocietyTask task)
    {
        var index = _tasks.FindIndex(item => item.TaskId == task.TaskId);
        if (index >= 0)
        {
            _tasks[index] = task;
            SaveChanges();
        }
    }

    public IReadOnlyList<Announcement> GetAnnouncements() => _announcements.ToList();

    public Announcement AddAnnouncement(Announcement announcement)
    {
        announcement.AnnouncementId = _nextAnnouncementId++;
        announcement.PostedAt = DateTime.Now;
        _announcements.Add(announcement);
        SaveChanges();
        return announcement;
    }

    public AppSnapshot GetSnapshot()
    {
        return new AppSnapshot
        {
            Users = GetUsers(),
            Societies = GetSocieties(),
            Memberships = GetMemberships(),
            Events = GetEvents(),
            Registrations = GetRegistrations(),
            Tasks = GetTasks(),
            Announcements = GetAnnouncements()
        };
    }

    private void Seed()
    {
        var admin = AddUser(new UserAccount
        {
            FullName = "Campus Admin",
            Email = "admin@fast.edu.pk",
            PasswordHash = PasswordHasher.Hash("admin123"),
            Role = UserRole.Admin
        });

        var head = AddUser(new UserAccount
        {
            FullName = "Society Head",
            Email = "head@fast.edu.pk",
            PasswordHash = PasswordHasher.Hash("head123"),
            Role = UserRole.SocietyHead
        });

        var student = AddUser(new UserAccount
        {
            FullName = "FAST Student",
            Email = "student@fast.edu.pk",
            PasswordHash = PasswordHasher.Hash("student123"),
            Role = UserRole.Student
        });

        var volunteer = AddUser(new UserAccount
        {
            FullName = "Event Volunteer",
            Email = "volunteer@fast.edu.pk",
            PasswordHash = PasswordHasher.Hash("volunteer123"),
            Role = UserRole.Student
        });

        var developers = AddSociety(new Society
        {
            SocietyName = "Developers Club",
            Category = "Technology",
            Description = "Workshops, hackathons, and peer programming sessions.",
            HeadUserId = head.UserId,
            Status = SocietyStatus.Active
        });

        var gaming = AddSociety(new Society
        {
            SocietyName = "Gaming Society",
            Category = "Entertainment",
            Description = "Esports events, game jams, and campus tournaments.",
            HeadUserId = head.UserId,
            Status = SocietyStatus.Active
        });

        AddSociety(new Society
        {
            SocietyName = "Literary Society",
            Category = "Arts",
            Description = "Debates, writing circles, poetry nights, and book sessions.",
            HeadUserId = null,
            Status = SocietyStatus.Pending
        });

        AddMembership(new Membership
        {
            UserId = head.UserId,
            SocietyId = developers.SocietyId,
            Status = MembershipStatus.Approved,
            RoleInSociety = "Head",
            ReviewedAt = DateTime.Now
        });

        AddMembership(new Membership
        {
            UserId = student.UserId,
            SocietyId = developers.SocietyId,
            Status = MembershipStatus.Approved,
            RoleInSociety = "Member",
            ReviewedAt = DateTime.Now
        });

        AddMembership(new Membership
        {
            UserId = volunteer.UserId,
            SocietyId = gaming.SocietyId,
            Status = MembershipStatus.Pending,
            RoleInSociety = "Member"
        });

        var workshop = AddEvent(new SocietyEvent
        {
            SocietyId = developers.SocietyId,
            Title = "Git and GitHub Workshop",
            Description = "Hands-on version control training for new members.",
            Venue = "CS Lab 2",
            StartsAt = DateTime.Now.AddDays(5).Date.AddHours(14),
            Capacity = 40,
            Status = SocietyEventStatus.Approved,
            ApprovedByAdminId = admin.UserId
        });

        AddEvent(new SocietyEvent
        {
            SocietyId = gaming.SocietyId,
            Title = "Inter-Department FIFA Cup",
            Description = "Knockout competition with society-managed brackets.",
            Venue = "Student Center",
            StartsAt = DateTime.Now.AddDays(10).Date.AddHours(16),
            Capacity = 32,
            Status = SocietyEventStatus.PendingApproval
        });

        AddRegistration(new EventRegistration
        {
            EventId = workshop.EventId,
            UserId = student.UserId,
            TicketCode = "FAST-DEV-0001"
        });

        AddTask(new SocietyTask
        {
            SocietyId = developers.SocietyId,
            AssignedToUserId = student.UserId,
            Title = "Prepare registration desk",
            Description = "Print attendee sheet and arrange sign-in station.",
            DueDate = DateTime.Now.AddDays(4),
            Status = SocietyTaskStatus.InProgress
        });

        AddAnnouncement(new Announcement
        {
            SocietyId = developers.SocietyId,
            PostedByUserId = head.UserId,
            Title = "Workshop registrations open",
            Body = "Developers Club members can reserve seats from the Events tab."
        });
    }

    private bool Load()
    {
        if (!File.Exists(_storagePath))
        {
            return false;
        }

        try
        {
            var json = File.ReadAllText(_storagePath);
            var data = JsonSerializer.Deserialize<RepositoryData>(json, JsonOptions);
            if (data is null || data.Users.Count == 0)
            {
                return false;
            }

            _users.AddRange(data.Users);
            _societies.AddRange(data.Societies);
            _memberships.AddRange(data.Memberships);
            _events.AddRange(data.Events);
            _registrations.AddRange(data.Registrations);
            _tasks.AddRange(data.Tasks);
            _announcements.AddRange(data.Announcements);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private void SaveChanges()
    {
        if (!_saveEnabled)
        {
            return;
        }

        var directory = Path.GetDirectoryName(_storagePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var data = new RepositoryData
        {
            Users = [.. _users],
            Societies = [.. _societies],
            Memberships = [.. _memberships],
            Events = [.. _events],
            Registrations = [.. _registrations],
            Tasks = [.. _tasks],
            Announcements = [.. _announcements]
        };

        File.WriteAllText(_storagePath, JsonSerializer.Serialize(data, JsonOptions));
    }

    private void UpdateNextIds()
    {
        _nextUserId = NextId(_users.Select(user => user.UserId));
        _nextSocietyId = NextId(_societies.Select(society => society.SocietyId));
        _nextMembershipId = NextId(_memberships.Select(membership => membership.MembershipId));
        _nextEventId = NextId(_events.Select(societyEvent => societyEvent.EventId));
        _nextRegistrationId = NextId(_registrations.Select(registration => registration.RegistrationId));
        _nextTaskId = NextId(_tasks.Select(task => task.TaskId));
        _nextAnnouncementId = NextId(_announcements.Select(announcement => announcement.AnnouncementId));
    }

    private static int NextId(IEnumerable<int> ids)
    {
        return ids.DefaultIfEmpty(0).Max() + 1;
    }

    private static string DefaultStoragePath()
    {
        var overridePath = Environment.GetEnvironmentVariable("FAST_SMS_DATA_FILE");
        if (!string.IsNullOrWhiteSpace(overridePath))
        {
            return overridePath;
        }

        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "FastSocietiesManagementSystem");

        return Path.Combine(folder, "data.json");
    }

    private sealed class RepositoryData
    {
        public List<UserAccount> Users { get; set; } = [];
        public List<Society> Societies { get; set; } = [];
        public List<Membership> Memberships { get; set; } = [];
        public List<SocietyEvent> Events { get; set; } = [];
        public List<EventRegistration> Registrations { get; set; } = [];
        public List<SocietyTask> Tasks { get; set; } = [];
        public List<Announcement> Announcements { get; set; } = [];
    }
}
