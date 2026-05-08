using FastSocieties.WinForms.Models;

namespace FastSocieties.Tests;

[TestClass]
public sealed class SocietyManagementServiceTests
{
    [TestMethod]
    public void Authenticate_WithValidSeededStudent_ReturnsStudentAccount()
    {
        using var scenario = TestScenario.Create();

        var user = scenario.Service.Authenticate("student@fast.edu.pk", "student123");

        Assert.AreEqual(UserRole.Student, user.Role);
        Assert.AreEqual("FAST Student", user.FullName);
    }

    [TestMethod]
    public void Authenticate_WithWrongPassword_ThrowsInvalidOperationException()
    {
        using var scenario = TestScenario.Create();

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            scenario.Service.Authenticate("student@fast.edu.pk", "bad-password"));

        StringAssert.Contains(exception.Message, "Invalid credentials");
    }

    [TestMethod]
    public void CreateAccount_WithDuplicateEmail_ThrowsInvalidOperationException()
    {
        using var scenario = TestScenario.Create();

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            scenario.Service.CreateAccount("Duplicate Student", "STUDENT@fast.edu.pk", "student123", UserRole.Student));

        StringAssert.Contains(exception.Message, "already exists");
    }

    [TestMethod]
    public void CreateAccount_WithValidData_NormalizesEmailAndHashesPassword()
    {
        using var scenario = TestScenario.Create();

        var createdUser = scenario.Service.CreateAccount("New Student", " NEW.Student@FAST.edu.pk ", "new123", UserRole.Student);

        Assert.AreEqual("new.student@fast.edu.pk", createdUser.Email);
        Assert.AreNotEqual("new123", createdUser.PasswordHash);
        Assert.IsTrue(createdUser.PasswordHash.Length > 30);
    }

    [TestMethod]
    public void ApplyForMembership_WithActiveSociety_CreatesPendingRequest()
    {
        using var scenario = TestScenario.Create();
        var newStudent = scenario.Service.CreateAccount("Robotics Applicant", "robotics.applicant@fast.edu.pk", "robot123", UserRole.Student);
        var society = scenario.Service.CreateSociety(scenario.Admin, "Robotics Society", "Technology", "Robotics projects");

        var membership = scenario.Service.ApplyForMembership(newStudent, society.SocietyId);

        Assert.AreEqual(newStudent.UserId, membership.UserId);
        Assert.AreEqual(society.SocietyId, membership.SocietyId);
        Assert.AreEqual(MembershipStatus.Pending, membership.Status);
    }

    [TestMethod]
    public void ApplyForMembership_WithDuplicateRequest_ThrowsInvalidOperationException()
    {
        using var scenario = TestScenario.Create();
        var newStudent = scenario.Service.CreateAccount("Duplicate Applicant", "duplicate.applicant@fast.edu.pk", "duplicate123", UserRole.Student);
        var society = scenario.Service.CreateSociety(scenario.Admin, "AI Society", "Technology", "AI talks");
        scenario.Service.ApplyForMembership(newStudent, society.SocietyId);

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            scenario.Service.ApplyForMembership(newStudent, society.SocietyId));

        StringAssert.Contains(exception.Message, "already exists");
    }

    [TestMethod]
    public void ApplyForMembership_WithSuspendedSociety_ThrowsInvalidOperationException()
    {
        using var scenario = TestScenario.Create();
        var newStudent = scenario.Service.CreateAccount("Suspended Applicant", "suspended.applicant@fast.edu.pk", "suspended123", UserRole.Student);
        var society = scenario.Service.CreateSociety(scenario.Admin, "Paused Society", "General", "Paused");
        scenario.Service.ChangeSocietyStatus(scenario.Admin, society.SocietyId, SocietyStatus.Suspended);

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            scenario.Service.ApplyForMembership(newStudent, society.SocietyId));

        StringAssert.Contains(exception.Message, "active societies");
    }

    [TestMethod]
    public void ReviewMembership_ByOwningSocietyHead_ApprovesRequest()
    {
        using var scenario = TestScenario.Create();
        var newStudent = scenario.Service.CreateAccount("Member Applicant", "member.applicant@fast.edu.pk", "member123", UserRole.Student);
        var membership = scenario.Service.ApplyForMembership(newStudent, scenario.DevelopersClub.SocietyId);

        scenario.Service.ReviewMembership(scenario.Head, membership.MembershipId, MembershipStatus.Approved);

        var updatedMembership = scenario.Repository.GetMemberships().Single(item => item.MembershipId == membership.MembershipId);
        Assert.AreEqual(MembershipStatus.Approved, updatedMembership.Status);
        Assert.IsNotNull(updatedMembership.ReviewedAt);
    }

    [TestMethod]
    public void RegisterForEvent_WithApprovedEvent_IssuesTicket()
    {
        using var scenario = TestScenario.Create();

        var registration = scenario.Service.RegisterForEvent(scenario.Volunteer, scenario.GitWorkshop.EventId);

        Assert.AreEqual(scenario.Volunteer.UserId, registration.UserId);
        Assert.AreEqual(scenario.GitWorkshop.EventId, registration.EventId);
        StringAssert.StartsWith(registration.TicketCode, "FAST-");
    }

    [TestMethod]
    public void RegisterForEvent_WhenAlreadyRegistered_ThrowsInvalidOperationException()
    {
        using var scenario = TestScenario.Create();

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            scenario.Service.RegisterForEvent(scenario.Student, scenario.GitWorkshop.EventId));

        StringAssert.Contains(exception.Message, "already registered");
    }

    [TestMethod]
    public void RegisterForEvent_WhenEventIsFull_ThrowsInvalidOperationException()
    {
        using var scenario = TestScenario.Create();
        var eventItem = scenario.Service.CreateEvent(
            scenario.Admin,
            scenario.DevelopersClub.SocietyId,
            "One Seat Session",
            "CS Lab 1",
            DateTime.Now.AddDays(2),
            1,
            "Capacity test");
        scenario.Service.RegisterForEvent(scenario.Student, eventItem.EventId);

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            scenario.Service.RegisterForEvent(scenario.Volunteer, eventItem.EventId));

        StringAssert.Contains(exception.Message, "full");
    }

    [TestMethod]
    public void AssignTask_ToApprovedMember_CreatesOpenTask()
    {
        using var scenario = TestScenario.Create();

        var task = scenario.Service.AssignTask(
            scenario.Head,
            scenario.DevelopersClub.SocietyId,
            scenario.Student.UserId,
            "Prepare posters",
            "Design event posters",
            DateTime.Now.AddDays(3));

        Assert.AreEqual(scenario.Student.UserId, task.AssignedToUserId);
        Assert.AreEqual(SocietyTaskStatus.Open, task.Status);
    }

    [TestMethod]
    public void AssignTask_ToPendingMember_ThrowsInvalidOperationException()
    {
        using var scenario = TestScenario.Create();

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            scenario.Service.AssignTask(
                scenario.Head,
                scenario.GamingSociety.SocietyId,
                scenario.Volunteer.UserId,
                "Manage bracket",
                "Prepare tournament bracket",
                DateTime.Now.AddDays(3)));

        StringAssert.Contains(exception.Message, "approved society members");
    }

    [TestMethod]
    public void BuildReport_WithSeededData_ReturnsDashboardCounts()
    {
        using var scenario = TestScenario.Create();

        var report = scenario.Service.BuildReport();

        Assert.AreEqual(2, report.TotalStudents);
        Assert.AreEqual(2, report.ActiveSocieties);
        Assert.AreEqual(1, report.PendingSocieties);
        Assert.AreEqual(1, report.PendingMemberships);
        Assert.AreEqual(1, report.TicketCount);
        Assert.AreEqual("Developers Club", report.MostActiveSociety);
    }
}