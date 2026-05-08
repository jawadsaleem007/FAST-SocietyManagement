using FastSocieties.WinForms.Data;
using FastSocieties.WinForms.Models;
using FastSocieties.WinForms.Services;

namespace FastSocieties.Tests;

[TestClass]
[TestCategory("FaultInjection")]
public sealed class FaultInjectionTests
{
    [TestMethod]
    public void InjectedUserStoreReadFailure_Authenticate_ThrowsInjectedFault()
    {
        var repository = FaultInjectingRepository.CreateHealthyFixture();
        repository.ThrowOnUserRead = true;
        var service = new SocietyManagementService(repository);

        var exception = Assert.ThrowsException<InjectedFaultException>(() =>
            service.Authenticate("student@fast.edu.pk", "student123"));

        StringAssert.Contains(exception.Message, "user-store read");
    }

    [TestMethod]
    public void InjectedRegistrationWriteFailure_RegisterForEvent_DoesNotPersistTicket()
    {
        var repository = FaultInjectingRepository.CreateHealthyFixture();
        repository.ThrowOnRegistrationWrite = true;
        var service = new SocietyManagementService(repository);
        var registrationsBeforeFault = repository.Registrations.Count;

        var exception = Assert.ThrowsException<InjectedFaultException>(() =>
            service.RegisterForEvent(repository.Student, repository.ApprovedEvent.EventId));

        StringAssert.Contains(exception.Message, "registration write");
        Assert.AreEqual(registrationsBeforeFault, repository.Registrations.Count);
    }

    [TestMethod]
    public void InjectedDuplicateRegistrationState_RegisterForEvent_IsRejectedBeforeWrite()
    {
        var repository = FaultInjectingRepository.CreateHealthyFixture();
        repository.Registrations.Add(new EventRegistration
        {
            RegistrationId = 1,
            EventId = repository.ApprovedEvent.EventId,
            UserId = repository.Student.UserId,
            TicketCode = "FAULT-DUPLICATE"
        });
        var service = new SocietyManagementService(repository);
        var registrationsBeforeAttempt = repository.Registrations.Count;

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            service.RegisterForEvent(repository.Student, repository.ApprovedEvent.EventId));

        StringAssert.Contains(exception.Message, "already registered");
        Assert.AreEqual(registrationsBeforeAttempt, repository.Registrations.Count);
    }

    [TestMethod]
    public void InjectedOverCapacityState_RegisterForEvent_IsRejected()
    {
        var repository = FaultInjectingRepository.CreateHealthyFixture();
        repository.ApprovedEvent.Capacity = 1;
        repository.Registrations.Add(new EventRegistration
        {
            RegistrationId = 1,
            EventId = repository.ApprovedEvent.EventId,
            UserId = repository.Volunteer.UserId,
            TicketCode = "FAULT-FULL"
        });
        var service = new SocietyManagementService(repository);

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            service.RegisterForEvent(repository.Student, repository.ApprovedEvent.EventId));

        StringAssert.Contains(exception.Message, "full");
    }

    [TestMethod]
    public void InjectedInactiveActorFault_ApplyForMembership_IsRejected()
    {
        var repository = FaultInjectingRepository.CreateHealthyFixture();
        repository.Student.IsActive = false;
        var service = new SocietyManagementService(repository);

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            service.ApplyForMembership(repository.Student, repository.ActiveSociety.SocietyId));

        StringAssert.Contains(exception.Message, "active account");
    }

    [TestMethod]
    public void InjectedOrphanedRegistration_BuildReport_UsesValidJoinedRowsOnlyForMostActiveSociety()
    {
        var repository = FaultInjectingRepository.CreateHealthyFixture();
        repository.Registrations.Add(new EventRegistration
        {
            RegistrationId = 1,
            EventId = repository.ApprovedEvent.EventId,
            UserId = repository.Student.UserId,
            TicketCode = "FAST-VALID"
        });
        repository.Registrations.Add(new EventRegistration
        {
            RegistrationId = 2,
            EventId = 999,
            UserId = repository.Volunteer.UserId,
            TicketCode = "FAULT-ORPHAN"
        });
        var service = new SocietyManagementService(repository);

        var report = service.BuildReport();

        Assert.AreEqual(2, report.TicketCount);
        Assert.AreEqual("Developers Club", report.MostActiveSociety);
    }

    private sealed class FaultInjectingRepository : ISocietyRepository
    {
        private int _nextUserId = 10;
        private int _nextSocietyId = 10;
        private int _nextMembershipId = 10;
        private int _nextEventId = 10;
        private int _nextRegistrationId = 10;
        private int _nextTaskId = 10;
        private int _nextAnnouncementId = 10;

        private FaultInjectingRepository()
        {
        }

        public bool ThrowOnUserRead { get; set; }
        public bool ThrowOnRegistrationWrite { get; set; }

        public List<UserAccount> Users { get; } = [];
        public List<Society> Societies { get; } = [];
        public List<Membership> Memberships { get; } = [];
        public List<SocietyEvent> Events { get; } = [];
        public List<EventRegistration> Registrations { get; } = [];
        public List<SocietyTask> Tasks { get; } = [];
        public List<Announcement> Announcements { get; } = [];

        public UserAccount Student => Users.Single(user => user.Email == "student@fast.edu.pk");
        public UserAccount Volunteer => Users.Single(user => user.Email == "volunteer@fast.edu.pk");
        public Society ActiveSociety => Societies.Single(society => society.SocietyName == "Developers Club");
        public SocietyEvent ApprovedEvent => Events.Single(societyEvent => societyEvent.Title == "Fault Injection Workshop");

        public static FaultInjectingRepository CreateHealthyFixture()
        {
            var repository = new FaultInjectingRepository();
            repository.Users.AddRange([
                new UserAccount
                {
                    UserId = 1,
                    FullName = "Campus Admin",
                    Email = "admin@fast.edu.pk",
                    PasswordHash = PasswordHasher.Hash("admin123"),
                    Role = UserRole.Admin,
                    IsActive = true
                },
                new UserAccount
                {
                    UserId = 2,
                    FullName = "Society Head",
                    Email = "head@fast.edu.pk",
                    PasswordHash = PasswordHasher.Hash("head123"),
                    Role = UserRole.SocietyHead,
                    IsActive = true
                },
                new UserAccount
                {
                    UserId = 3,
                    FullName = "FAST Student",
                    Email = "student@fast.edu.pk",
                    PasswordHash = PasswordHasher.Hash("student123"),
                    Role = UserRole.Student,
                    IsActive = true
                },
                new UserAccount
                {
                    UserId = 4,
                    FullName = "Event Volunteer",
                    Email = "volunteer@fast.edu.pk",
                    PasswordHash = PasswordHasher.Hash("volunteer123"),
                    Role = UserRole.Student,
                    IsActive = true
                }
            ]);
            repository.Societies.Add(new Society
            {
                SocietyId = 1,
                SocietyName = "Developers Club",
                Category = "Technology",
                HeadUserId = 2,
                Status = SocietyStatus.Active
            });
            repository.Memberships.Add(new Membership
            {
                MembershipId = 1,
                SocietyId = 1,
                UserId = 3,
                Status = MembershipStatus.Approved,
                RoleInSociety = "Member"
            });
            repository.Events.Add(new SocietyEvent
            {
                EventId = 1,
                SocietyId = 1,
                Title = "Fault Injection Workshop",
                Venue = "CS Lab 2",
                StartsAt = DateTime.Now.AddDays(2),
                Capacity = 2,
                Status = SocietyEventStatus.Approved,
                ApprovedByAdminId = 1
            });

            return repository;
        }

        public IReadOnlyList<UserAccount> GetUsers()
        {
            if (ThrowOnUserRead)
            {
                throw new InjectedFaultException("Injected user-store read fault.");
            }

            return Users.ToList();
        }

        public UserAccount AddUser(UserAccount user)
        {
            user.UserId = _nextUserId++;
            Users.Add(user);
            return user;
        }

        public void UpdateUser(UserAccount user)
        {
            Replace(Users, item => item.UserId == user.UserId, user);
        }

        public IReadOnlyList<Society> GetSocieties() => Societies.ToList();

        public Society AddSociety(Society society)
        {
            society.SocietyId = _nextSocietyId++;
            Societies.Add(society);
            return society;
        }

        public void UpdateSociety(Society society)
        {
            Replace(Societies, item => item.SocietyId == society.SocietyId, society);
        }

        public IReadOnlyList<Membership> GetMemberships() => Memberships.ToList();

        public Membership AddMembership(Membership membership)
        {
            membership.MembershipId = _nextMembershipId++;
            Memberships.Add(membership);
            return membership;
        }

        public void UpdateMembership(Membership membership)
        {
            Replace(Memberships, item => item.MembershipId == membership.MembershipId, membership);
        }

        public IReadOnlyList<SocietyEvent> GetEvents() => Events.ToList();

        public SocietyEvent AddEvent(SocietyEvent societyEvent)
        {
            societyEvent.EventId = _nextEventId++;
            Events.Add(societyEvent);
            return societyEvent;
        }

        public void UpdateEvent(SocietyEvent societyEvent)
        {
            Replace(Events, item => item.EventId == societyEvent.EventId, societyEvent);
        }

        public IReadOnlyList<EventRegistration> GetRegistrations() => Registrations.ToList();

        public EventRegistration AddRegistration(EventRegistration registration)
        {
            if (ThrowOnRegistrationWrite)
            {
                throw new InjectedFaultException("Injected registration write fault.");
            }

            registration.RegistrationId = _nextRegistrationId++;
            Registrations.Add(registration);
            return registration;
        }

        public IReadOnlyList<SocietyTask> GetTasks() => Tasks.ToList();

        public SocietyTask AddTask(SocietyTask task)
        {
            task.TaskId = _nextTaskId++;
            Tasks.Add(task);
            return task;
        }

        public void UpdateTask(SocietyTask task)
        {
            Replace(Tasks, item => item.TaskId == task.TaskId, task);
        }

        public IReadOnlyList<Announcement> GetAnnouncements() => Announcements.ToList();

        public Announcement AddAnnouncement(Announcement announcement)
        {
            announcement.AnnouncementId = _nextAnnouncementId++;
            Announcements.Add(announcement);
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

        private static void Replace<TItem>(List<TItem> items, Predicate<TItem> match, TItem replacement)
        {
            var index = items.FindIndex(match);
            if (index >= 0)
            {
                items[index] = replacement;
            }
        }
    }

    private sealed class InjectedFaultException : Exception
    {
        public InjectedFaultException(string message) : base(message)
        {
        }
    }
}