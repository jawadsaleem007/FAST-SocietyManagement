using FastSocieties.WinForms.Data;
using FastSocieties.WinForms.Models;

namespace FastSocieties.WinForms.Services;

public sealed class SocietyManagementService
{
    private readonly ISocietyRepository _repository;

    public SocietyManagementService(ISocietyRepository repository)
    {
        _repository = repository;
    }

    public AppSnapshot GetSnapshot() => _repository.GetSnapshot();

    public UserAccount Authenticate(string email, string password)
    {
        var user = _repository.GetUsers().FirstOrDefault(item =>
            item.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase));

        if (user is null || !user.IsActive || !PasswordHasher.Verify(password, user.PasswordHash))
        {
            throw new InvalidOperationException("Invalid credentials or inactive account.");
        }

        return user;
    }

    public UserAccount CreateAccount(string fullName, string email, string password, UserRole role)
    {
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException("Name, email, and password are required.");
        }

        if (_repository.GetUsers().Any(user => user.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("An account already exists for this email.");
        }

        return _repository.AddUser(new UserAccount
        {
            FullName = fullName.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = PasswordHasher.Hash(password),
            Role = role,
            IsActive = true,
            CreatedAt = DateTime.Now
        });
    }

    public Society CreateSociety(UserAccount actor, string name, string category, string description)
    {
        EnsureActor(actor);
        if (actor.Role == UserRole.Student)
        {
            throw new InvalidOperationException("Only society heads and admins can create society profiles.");
        }

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(category))
        {
            throw new ArgumentException("Society name and category are required.");
        }

        if (_repository.GetSocieties().Any(society => society.SocietyName.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("A society with this name already exists.");
        }

        var status = actor.Role == UserRole.Admin ? SocietyStatus.Active : SocietyStatus.Pending;
        return _repository.AddSociety(new Society
        {
            SocietyName = name.Trim(),
            Category = category.Trim(),
            Description = description.Trim(),
            HeadUserId = actor.Role == UserRole.SocietyHead ? actor.UserId : null,
            Status = status,
            CreatedAt = DateTime.Now
        });
    }

    public void ChangeSocietyStatus(UserAccount actor, int societyId, SocietyStatus status)
    {
        EnsureAdmin(actor);
        var society = FindSociety(societyId);
        society.Status = status;
        _repository.UpdateSociety(society);
    }

    public Membership ApplyForMembership(UserAccount actor, int societyId)
    {
        EnsureActor(actor);
        var society = FindSociety(societyId);
        if (society.Status != SocietyStatus.Active)
        {
            throw new InvalidOperationException("Membership applications are allowed only for active societies.");
        }

        var existing = _repository.GetMemberships().FirstOrDefault(membership =>
            membership.UserId == actor.UserId && membership.SocietyId == societyId && membership.Status != MembershipStatus.Rejected);

        if (existing is not null)
        {
            throw new InvalidOperationException("A pending or approved membership already exists.");
        }

        return _repository.AddMembership(new Membership
        {
            UserId = actor.UserId,
            SocietyId = societyId,
            Status = MembershipStatus.Pending,
            RoleInSociety = "Member",
            RequestedAt = DateTime.Now
        });
    }

    public void ReviewMembership(UserAccount actor, int membershipId, MembershipStatus status)
    {
        if (status == MembershipStatus.Pending)
        {
            throw new ArgumentException("Review outcome must be approved or rejected.");
        }

        var membership = FindMembership(membershipId);
        EnsureCanManageSociety(actor, membership.SocietyId);
        membership.Status = status;
        membership.ReviewedAt = DateTime.Now;
        _repository.UpdateMembership(membership);
    }

    public SocietyEvent CreateEvent(UserAccount actor, int societyId, string title, string venue, DateTime startsAt, int capacity, string description)
    {
        EnsureCanManageSociety(actor, societyId);
        var society = FindSociety(societyId);
        if (society.Status != SocietyStatus.Active)
        {
            throw new InvalidOperationException("Events can be created only for active societies.");
        }

        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(venue) || capacity <= 0)
        {
            throw new ArgumentException("Event title, venue, and positive capacity are required.");
        }

        return _repository.AddEvent(new SocietyEvent
        {
            SocietyId = societyId,
            Title = title.Trim(),
            Description = description.Trim(),
            Venue = venue.Trim(),
            StartsAt = startsAt,
            Capacity = capacity,
            Status = actor.Role == UserRole.Admin ? SocietyEventStatus.Approved : SocietyEventStatus.PendingApproval,
            ApprovedByAdminId = actor.Role == UserRole.Admin ? actor.UserId : null,
            CreatedAt = DateTime.Now
        });
    }

    public void UpdateEvent(UserAccount actor, int eventId, string title, string venue, DateTime startsAt, int capacity, string description)
    {
        var societyEvent = FindEvent(eventId);
        EnsureCanManageSociety(actor, societyEvent.SocietyId);
        if (societyEvent.Status == SocietyEventStatus.Cancelled)
        {
            throw new InvalidOperationException("Cancelled events cannot be edited.");
        }

        societyEvent.Title = title.Trim();
        societyEvent.Venue = venue.Trim();
        societyEvent.StartsAt = startsAt;
        societyEvent.Capacity = capacity;
        societyEvent.Description = description.Trim();
        societyEvent.Status = actor.Role == UserRole.Admin ? societyEvent.Status : SocietyEventStatus.PendingApproval;
        _repository.UpdateEvent(societyEvent);
    }

    public void CancelEvent(UserAccount actor, int eventId)
    {
        var societyEvent = FindEvent(eventId);
        EnsureCanManageSociety(actor, societyEvent.SocietyId);
        societyEvent.Status = SocietyEventStatus.Cancelled;
        _repository.UpdateEvent(societyEvent);
    }

    public void ApproveEvent(UserAccount actor, int eventId)
    {
        EnsureAdmin(actor);
        var societyEvent = FindEvent(eventId);
        if (societyEvent.Status == SocietyEventStatus.Cancelled)
        {
            throw new InvalidOperationException("Cancelled events cannot be approved.");
        }

        societyEvent.Status = SocietyEventStatus.Approved;
        societyEvent.ApprovedByAdminId = actor.UserId;
        _repository.UpdateEvent(societyEvent);
    }

    public EventRegistration RegisterForEvent(UserAccount actor, int eventId)
    {
        EnsureActor(actor);
        var societyEvent = FindEvent(eventId);
        if (societyEvent.Status != SocietyEventStatus.Approved)
        {
            throw new InvalidOperationException("Only approved events are open for registration.");
        }

        var registrations = _repository.GetRegistrations();
        if (registrations.Any(registration => registration.UserId == actor.UserId && registration.EventId == eventId))
        {
            throw new InvalidOperationException("You are already registered for this event.");
        }

        var usedSeats = registrations.Count(registration => registration.EventId == eventId);
        if (usedSeats >= societyEvent.Capacity)
        {
            throw new InvalidOperationException("This event is already full.");
        }

        return _repository.AddRegistration(new EventRegistration
        {
            EventId = eventId,
            UserId = actor.UserId,
            TicketCode = $"FAST-{societyEvent.SocietyId:D2}-{eventId:D3}-{actor.UserId:D4}",
            RegisteredAt = DateTime.Now
        });
    }

    public SocietyTask AssignTask(UserAccount actor, int societyId, int assignedToUserId, string title, string description, DateTime dueDate)
    {
        EnsureCanManageSociety(actor, societyId);
        var approvedMember = _repository.GetMemberships().Any(membership =>
            membership.SocietyId == societyId && membership.UserId == assignedToUserId && membership.Status == MembershipStatus.Approved);

        if (!approvedMember)
        {
            throw new InvalidOperationException("Tasks can be assigned only to approved society members.");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Task title is required.");
        }

        return _repository.AddTask(new SocietyTask
        {
            SocietyId = societyId,
            AssignedToUserId = assignedToUserId,
            Title = title.Trim(),
            Description = description.Trim(),
            DueDate = dueDate,
            Status = SocietyTaskStatus.Open,
            AssignedAt = DateTime.Now
        });
    }

    public void UpdateTaskStatus(UserAccount actor, int taskId, SocietyTaskStatus status)
    {
        EnsureActor(actor);
        var task = FindTask(taskId);
        if (actor.Role != UserRole.Admin && actor.UserId != task.AssignedToUserId)
        {
            EnsureCanManageSociety(actor, task.SocietyId);
        }

        task.Status = status;
        _repository.UpdateTask(task);
    }

    public Announcement PostAnnouncement(UserAccount actor, int? societyId, string title, string body)
    {
        EnsureActor(actor);
        if (societyId.HasValue)
        {
            EnsureCanManageSociety(actor, societyId.Value);
        }
        else
        {
            EnsureAdmin(actor);
        }

        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(body))
        {
            throw new ArgumentException("Announcement title and body are required.");
        }

        return _repository.AddAnnouncement(new Announcement
        {
            SocietyId = societyId,
            PostedByUserId = actor.UserId,
            Title = title.Trim(),
            Body = body.Trim(),
            PostedAt = DateTime.Now
        });
    }

    public DashboardReport BuildReport()
    {
        var snapshot = _repository.GetSnapshot();
        var activeSocietyIds = snapshot.Societies
            .Where(society => society.Status == SocietyStatus.Active)
            .Select(society => society.SocietyId)
            .ToHashSet();

        var mostActiveSociety = snapshot.Registrations
            .Join(snapshot.Events, registration => registration.EventId, societyEvent => societyEvent.EventId, (registration, societyEvent) => societyEvent.SocietyId)
            .Where(activeSocietyIds.Contains)
            .GroupBy(societyId => societyId)
            .OrderByDescending(group => group.Count())
            .Select(group => snapshot.Societies.First(society => society.SocietyId == group.Key).SocietyName)
            .FirstOrDefault() ?? "N/A";

        return new DashboardReport
        {
            TotalStudents = snapshot.Users.Count(user => user.Role == UserRole.Student),
            ActiveSocieties = snapshot.Societies.Count(society => society.Status == SocietyStatus.Active),
            PendingSocieties = snapshot.Societies.Count(society => society.Status == SocietyStatus.Pending),
            PendingMemberships = snapshot.Memberships.Count(membership => membership.Status == MembershipStatus.Pending),
            ApprovedEvents = snapshot.Events.Count(societyEvent => societyEvent.Status == SocietyEventStatus.Approved),
            PendingEvents = snapshot.Events.Count(societyEvent => societyEvent.Status == SocietyEventStatus.PendingApproval),
            OpenTasks = snapshot.Tasks.Count(task => task.Status is SocietyTaskStatus.Open or SocietyTaskStatus.InProgress),
            TicketCount = snapshot.Registrations.Count,
            MostActiveSociety = mostActiveSociety
        };
    }

    private Society FindSociety(int societyId)
    {
        return _repository.GetSocieties().FirstOrDefault(society => society.SocietyId == societyId)
            ?? throw new InvalidOperationException("Society was not found.");
    }

    private Membership FindMembership(int membershipId)
    {
        return _repository.GetMemberships().FirstOrDefault(membership => membership.MembershipId == membershipId)
            ?? throw new InvalidOperationException("Membership request was not found.");
    }

    private SocietyEvent FindEvent(int eventId)
    {
        return _repository.GetEvents().FirstOrDefault(societyEvent => societyEvent.EventId == eventId)
            ?? throw new InvalidOperationException("Event was not found.");
    }

    private SocietyTask FindTask(int taskId)
    {
        return _repository.GetTasks().FirstOrDefault(task => task.TaskId == taskId)
            ?? throw new InvalidOperationException("Task was not found.");
    }

    private void EnsureCanManageSociety(UserAccount actor, int societyId)
    {
        EnsureActor(actor);
        if (actor.Role == UserRole.Admin)
        {
            return;
        }

        var society = FindSociety(societyId);
        if (actor.Role == UserRole.SocietyHead && society.HeadUserId == actor.UserId)
        {
            return;
        }

        throw new InvalidOperationException("This action requires society head or admin access.");
    }

    private static void EnsureActor(UserAccount actor)
    {
        if (actor is null || !actor.IsActive)
        {
            throw new InvalidOperationException("Please log in with an active account.");
        }
    }

    private static void EnsureAdmin(UserAccount actor)
    {
        EnsureActor(actor);
        if (actor.Role != UserRole.Admin)
        {
            throw new InvalidOperationException("This action requires admin access.");
        }
    }
}
