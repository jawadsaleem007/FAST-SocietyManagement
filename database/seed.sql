USE FastSocietiesDb;
GO

DECLARE @AdminId INT;
DECLARE @HeadId INT;
DECLARE @StudentId INT;
DECLARE @VolunteerId INT;
DECLARE @DevelopersId INT;
DECLARE @GamingId INT;
DECLARE @WorkshopId INT;

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'admin@fast.edu.pk')
BEGIN
    INSERT INTO dbo.Users (FullName, Email, PasswordHash, Role, IsActive, CreatedAt)
    VALUES (N'Campus Admin', N'admin@fast.edu.pk', N'240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9', N'Admin', 1, SYSUTCDATETIME());
END
SELECT @AdminId = UserId FROM dbo.Users WHERE Email = N'admin@fast.edu.pk';

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'head@fast.edu.pk')
BEGIN
    INSERT INTO dbo.Users (FullName, Email, PasswordHash, Role, IsActive, CreatedAt)
    VALUES (N'Society Head', N'head@fast.edu.pk', N'7FB69D64D085E299AF365F6783A4F0E3C77B6FD4BF14FEBDB3AF8BA0416F777D', N'SocietyHead', 1, SYSUTCDATETIME());
END
SELECT @HeadId = UserId FROM dbo.Users WHERE Email = N'head@fast.edu.pk';

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'student@fast.edu.pk')
BEGIN
    INSERT INTO dbo.Users (FullName, Email, PasswordHash, Role, IsActive, CreatedAt)
    VALUES (N'FAST Student', N'student@fast.edu.pk', N'703B0A3D6AD75B649A28ADDE7D83C6251DA457549263BC7FF45EC709B0A8448B', N'Student', 1, SYSUTCDATETIME());
END
SELECT @StudentId = UserId FROM dbo.Users WHERE Email = N'student@fast.edu.pk';

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'volunteer@fast.edu.pk')
BEGIN
    INSERT INTO dbo.Users (FullName, Email, PasswordHash, Role, IsActive, CreatedAt)
    VALUES (N'Event Volunteer', N'volunteer@fast.edu.pk', N'25A21EAB5FECA60534FC732FF65E27984B61E43D0C7A4614B9710CD01456C37A', N'Student', 1, SYSUTCDATETIME());
END
SELECT @VolunteerId = UserId FROM dbo.Users WHERE Email = N'volunteer@fast.edu.pk';

IF NOT EXISTS (SELECT 1 FROM dbo.Societies WHERE SocietyName = N'Developers Club')
BEGIN
    INSERT INTO dbo.Societies (SocietyName, Category, Description, HeadUserId, Status, CreatedAt)
    VALUES (N'Developers Club', N'Technology', N'Workshops, hackathons, and peer programming sessions.', @HeadId, N'Active', SYSUTCDATETIME());
END
SELECT @DevelopersId = SocietyId FROM dbo.Societies WHERE SocietyName = N'Developers Club';

IF NOT EXISTS (SELECT 1 FROM dbo.Societies WHERE SocietyName = N'Gaming Society')
BEGIN
    INSERT INTO dbo.Societies (SocietyName, Category, Description, HeadUserId, Status, CreatedAt)
    VALUES (N'Gaming Society', N'Entertainment', N'Esports events, game jams, and campus tournaments.', @HeadId, N'Active', SYSUTCDATETIME());
END
SELECT @GamingId = SocietyId FROM dbo.Societies WHERE SocietyName = N'Gaming Society';

IF NOT EXISTS (SELECT 1 FROM dbo.Societies WHERE SocietyName = N'Literary Society')
BEGIN
    INSERT INTO dbo.Societies (SocietyName, Category, Description, HeadUserId, Status, CreatedAt)
    VALUES (N'Literary Society', N'Arts', N'Debates, writing circles, poetry nights, and book sessions.', NULL, N'Pending', SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.Memberships WHERE UserId = @HeadId AND SocietyId = @DevelopersId AND Status IN (N'Pending', N'Approved'))
BEGIN
    INSERT INTO dbo.Memberships (UserId, SocietyId, Status, RoleInSociety, RequestedAt, ReviewedAt)
    VALUES (@HeadId, @DevelopersId, N'Approved', N'Head', SYSUTCDATETIME(), SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.Memberships WHERE UserId = @StudentId AND SocietyId = @DevelopersId AND Status IN (N'Pending', N'Approved'))
BEGIN
    INSERT INTO dbo.Memberships (UserId, SocietyId, Status, RoleInSociety, RequestedAt, ReviewedAt)
    VALUES (@StudentId, @DevelopersId, N'Approved', N'Member', SYSUTCDATETIME(), SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.Memberships WHERE UserId = @VolunteerId AND SocietyId = @GamingId AND Status IN (N'Pending', N'Approved'))
BEGIN
    INSERT INTO dbo.Memberships (UserId, SocietyId, Status, RoleInSociety, RequestedAt, ReviewedAt)
    VALUES (@VolunteerId, @GamingId, N'Pending', N'Member', SYSUTCDATETIME(), NULL);
END

IF NOT EXISTS (SELECT 1 FROM dbo.SocietyEvents WHERE Title = N'Git and GitHub Workshop' AND SocietyId = @DevelopersId)
BEGIN
    INSERT INTO dbo.SocietyEvents (SocietyId, Title, Description, Venue, StartsAt, Capacity, Status, ApprovedByAdminId, CreatedAt)
    VALUES (@DevelopersId, N'Git and GitHub Workshop', N'Hands-on version control training for new members.', N'CS Lab 2', DATEADD(DAY, 5, SYSUTCDATETIME()), 40, N'Approved', @AdminId, SYSUTCDATETIME());
END
SELECT @WorkshopId = EventId FROM dbo.SocietyEvents WHERE Title = N'Git and GitHub Workshop' AND SocietyId = @DevelopersId;

IF NOT EXISTS (SELECT 1 FROM dbo.SocietyEvents WHERE Title = N'Inter-Department FIFA Cup' AND SocietyId = @GamingId)
BEGIN
    INSERT INTO dbo.SocietyEvents (SocietyId, Title, Description, Venue, StartsAt, Capacity, Status, ApprovedByAdminId, CreatedAt)
    VALUES (@GamingId, N'Inter-Department FIFA Cup', N'Knockout competition with society-managed brackets.', N'Student Center', DATEADD(DAY, 10, SYSUTCDATETIME()), 32, N'PendingApproval', NULL, SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.EventRegistrations WHERE EventId = @WorkshopId AND UserId = @StudentId)
BEGIN
    INSERT INTO dbo.EventRegistrations (EventId, UserId, TicketCode, RegisteredAt)
    VALUES (@WorkshopId, @StudentId, N'FAST-DEV-0001', SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.SocietyTasks WHERE SocietyId = @DevelopersId AND AssignedToUserId = @StudentId AND Title = N'Prepare registration desk')
BEGIN
    INSERT INTO dbo.SocietyTasks (SocietyId, AssignedToUserId, Title, Description, DueDate, Status, AssignedAt)
    VALUES (@DevelopersId, @StudentId, N'Prepare registration desk', N'Print attendee sheet and arrange sign-in station.', DATEADD(DAY, 4, SYSUTCDATETIME()), N'InProgress', SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.Announcements WHERE SocietyId = @DevelopersId AND Title = N'Workshop registrations open')
BEGIN
    INSERT INTO dbo.Announcements (SocietyId, PostedByUserId, Title, Body, PostedAt)
    VALUES (@DevelopersId, @HeadId, N'Workshop registrations open', N'Developers Club members can reserve seats from the Events tab.', SYSUTCDATETIME());
END
GO
