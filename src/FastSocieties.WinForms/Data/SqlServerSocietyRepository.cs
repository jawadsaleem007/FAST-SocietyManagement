using FastSocieties.WinForms.Models;
using Microsoft.Data.SqlClient;

namespace FastSocieties.WinForms.Data;

public sealed class SqlServerSocietyRepository : ISocietyRepository
{
    private readonly string _connectionString;

    public SqlServerSocietyRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IReadOnlyList<UserAccount> GetUsers()
    {
        return Query("SELECT UserId, FullName, Email, PasswordHash, Role, IsActive, CreatedAt FROM dbo.Users ORDER BY FullName", MapUser);
    }

    public UserAccount AddUser(UserAccount user)
    {
        const string sql = @"
INSERT INTO dbo.Users (FullName, Email, PasswordHash, Role, IsActive, CreatedAt)
OUTPUT INSERTED.UserId
VALUES (@FullName, @Email, @PasswordHash, @Role, @IsActive, @CreatedAt);";

        user.UserId = ExecuteScalar<int>(sql,
            Parameter("@FullName", user.FullName),
            Parameter("@Email", user.Email),
            Parameter("@PasswordHash", user.PasswordHash),
            Parameter("@Role", user.Role.ToString()),
            Parameter("@IsActive", user.IsActive),
            Parameter("@CreatedAt", user.CreatedAt));
        return user;
    }

    public void UpdateUser(UserAccount user)
    {
        const string sql = @"
UPDATE dbo.Users
SET FullName = @FullName, Email = @Email, PasswordHash = @PasswordHash, Role = @Role, IsActive = @IsActive
WHERE UserId = @UserId;";
        Execute(sql,
            Parameter("@UserId", user.UserId),
            Parameter("@FullName", user.FullName),
            Parameter("@Email", user.Email),
            Parameter("@PasswordHash", user.PasswordHash),
            Parameter("@Role", user.Role.ToString()),
            Parameter("@IsActive", user.IsActive));
    }

    public IReadOnlyList<Society> GetSocieties()
    {
        return Query("SELECT SocietyId, SocietyName, Category, Description, HeadUserId, Status, CreatedAt FROM dbo.Societies ORDER BY SocietyName", MapSociety);
    }

    public Society AddSociety(Society society)
    {
        const string sql = @"
INSERT INTO dbo.Societies (SocietyName, Category, Description, HeadUserId, Status, CreatedAt)
OUTPUT INSERTED.SocietyId
VALUES (@SocietyName, @Category, @Description, @HeadUserId, @Status, @CreatedAt);";

        society.SocietyId = ExecuteScalar<int>(sql,
            Parameter("@SocietyName", society.SocietyName),
            Parameter("@Category", society.Category),
            Parameter("@Description", society.Description),
            Parameter("@HeadUserId", society.HeadUserId),
            Parameter("@Status", society.Status.ToString()),
            Parameter("@CreatedAt", society.CreatedAt));
        return society;
    }

    public void UpdateSociety(Society society)
    {
        const string sql = @"
UPDATE dbo.Societies
SET SocietyName = @SocietyName, Category = @Category, Description = @Description, HeadUserId = @HeadUserId, Status = @Status
WHERE SocietyId = @SocietyId;";
        Execute(sql,
            Parameter("@SocietyId", society.SocietyId),
            Parameter("@SocietyName", society.SocietyName),
            Parameter("@Category", society.Category),
            Parameter("@Description", society.Description),
            Parameter("@HeadUserId", society.HeadUserId),
            Parameter("@Status", society.Status.ToString()));
    }

    public IReadOnlyList<Membership> GetMemberships()
    {
        return Query("SELECT MembershipId, UserId, SocietyId, Status, RoleInSociety, RequestedAt, ReviewedAt FROM dbo.Memberships ORDER BY RequestedAt DESC", MapMembership);
    }

    public Membership AddMembership(Membership membership)
    {
        const string sql = @"
INSERT INTO dbo.Memberships (UserId, SocietyId, Status, RoleInSociety, RequestedAt, ReviewedAt)
OUTPUT INSERTED.MembershipId
VALUES (@UserId, @SocietyId, @Status, @RoleInSociety, @RequestedAt, @ReviewedAt);";

        membership.MembershipId = ExecuteScalar<int>(sql,
            Parameter("@UserId", membership.UserId),
            Parameter("@SocietyId", membership.SocietyId),
            Parameter("@Status", membership.Status.ToString()),
            Parameter("@RoleInSociety", membership.RoleInSociety),
            Parameter("@RequestedAt", membership.RequestedAt),
            Parameter("@ReviewedAt", membership.ReviewedAt));
        return membership;
    }

    public void UpdateMembership(Membership membership)
    {
        const string sql = @"
UPDATE dbo.Memberships
SET Status = @Status, RoleInSociety = @RoleInSociety, ReviewedAt = @ReviewedAt
WHERE MembershipId = @MembershipId;";
        Execute(sql,
            Parameter("@MembershipId", membership.MembershipId),
            Parameter("@Status", membership.Status.ToString()),
            Parameter("@RoleInSociety", membership.RoleInSociety),
            Parameter("@ReviewedAt", membership.ReviewedAt));
    }

    public IReadOnlyList<SocietyEvent> GetEvents()
    {
        return Query("SELECT EventId, SocietyId, Title, Description, Venue, StartsAt, Capacity, Status, ApprovedByAdminId, CreatedAt FROM dbo.SocietyEvents ORDER BY StartsAt", MapEvent);
    }

    public SocietyEvent AddEvent(SocietyEvent societyEvent)
    {
        const string sql = @"
INSERT INTO dbo.SocietyEvents (SocietyId, Title, Description, Venue, StartsAt, Capacity, Status, ApprovedByAdminId, CreatedAt)
OUTPUT INSERTED.EventId
VALUES (@SocietyId, @Title, @Description, @Venue, @StartsAt, @Capacity, @Status, @ApprovedByAdminId, @CreatedAt);";

        societyEvent.EventId = ExecuteScalar<int>(sql,
            Parameter("@SocietyId", societyEvent.SocietyId),
            Parameter("@Title", societyEvent.Title),
            Parameter("@Description", societyEvent.Description),
            Parameter("@Venue", societyEvent.Venue),
            Parameter("@StartsAt", societyEvent.StartsAt),
            Parameter("@Capacity", societyEvent.Capacity),
            Parameter("@Status", societyEvent.Status.ToString()),
            Parameter("@ApprovedByAdminId", societyEvent.ApprovedByAdminId),
            Parameter("@CreatedAt", societyEvent.CreatedAt));
        return societyEvent;
    }

    public void UpdateEvent(SocietyEvent societyEvent)
    {
        const string sql = @"
UPDATE dbo.SocietyEvents
SET SocietyId = @SocietyId, Title = @Title, Description = @Description, Venue = @Venue,
    StartsAt = @StartsAt, Capacity = @Capacity, Status = @Status, ApprovedByAdminId = @ApprovedByAdminId
WHERE EventId = @EventId;";
        Execute(sql,
            Parameter("@EventId", societyEvent.EventId),
            Parameter("@SocietyId", societyEvent.SocietyId),
            Parameter("@Title", societyEvent.Title),
            Parameter("@Description", societyEvent.Description),
            Parameter("@Venue", societyEvent.Venue),
            Parameter("@StartsAt", societyEvent.StartsAt),
            Parameter("@Capacity", societyEvent.Capacity),
            Parameter("@Status", societyEvent.Status.ToString()),
            Parameter("@ApprovedByAdminId", societyEvent.ApprovedByAdminId));
    }

    public IReadOnlyList<EventRegistration> GetRegistrations()
    {
        return Query("SELECT RegistrationId, EventId, UserId, TicketCode, RegisteredAt FROM dbo.EventRegistrations ORDER BY RegisteredAt DESC", MapRegistration);
    }

    public EventRegistration AddRegistration(EventRegistration registration)
    {
        const string sql = @"
INSERT INTO dbo.EventRegistrations (EventId, UserId, TicketCode, RegisteredAt)
OUTPUT INSERTED.RegistrationId
VALUES (@EventId, @UserId, @TicketCode, @RegisteredAt);";

        registration.RegistrationId = ExecuteScalar<int>(sql,
            Parameter("@EventId", registration.EventId),
            Parameter("@UserId", registration.UserId),
            Parameter("@TicketCode", registration.TicketCode),
            Parameter("@RegisteredAt", registration.RegisteredAt));
        return registration;
    }

    public IReadOnlyList<SocietyTask> GetTasks()
    {
        return Query("SELECT TaskId, SocietyId, AssignedToUserId, Title, Description, DueDate, Status, AssignedAt FROM dbo.SocietyTasks ORDER BY DueDate", MapTask);
    }

    public SocietyTask AddTask(SocietyTask task)
    {
        const string sql = @"
INSERT INTO dbo.SocietyTasks (SocietyId, AssignedToUserId, Title, Description, DueDate, Status, AssignedAt)
OUTPUT INSERTED.TaskId
VALUES (@SocietyId, @AssignedToUserId, @Title, @Description, @DueDate, @Status, @AssignedAt);";

        task.TaskId = ExecuteScalar<int>(sql,
            Parameter("@SocietyId", task.SocietyId),
            Parameter("@AssignedToUserId", task.AssignedToUserId),
            Parameter("@Title", task.Title),
            Parameter("@Description", task.Description),
            Parameter("@DueDate", task.DueDate),
            Parameter("@Status", task.Status.ToString()),
            Parameter("@AssignedAt", task.AssignedAt));
        return task;
    }

    public void UpdateTask(SocietyTask task)
    {
        const string sql = @"
UPDATE dbo.SocietyTasks
SET AssignedToUserId = @AssignedToUserId, Title = @Title, Description = @Description,
    DueDate = @DueDate, Status = @Status
WHERE TaskId = @TaskId;";
        Execute(sql,
            Parameter("@TaskId", task.TaskId),
            Parameter("@AssignedToUserId", task.AssignedToUserId),
            Parameter("@Title", task.Title),
            Parameter("@Description", task.Description),
            Parameter("@DueDate", task.DueDate),
            Parameter("@Status", task.Status.ToString()));
    }

    public IReadOnlyList<Announcement> GetAnnouncements()
    {
        return Query("SELECT AnnouncementId, SocietyId, PostedByUserId, Title, Body, PostedAt FROM dbo.Announcements ORDER BY PostedAt DESC", MapAnnouncement);
    }

    public Announcement AddAnnouncement(Announcement announcement)
    {
        const string sql = @"
INSERT INTO dbo.Announcements (SocietyId, PostedByUserId, Title, Body, PostedAt)
OUTPUT INSERTED.AnnouncementId
VALUES (@SocietyId, @PostedByUserId, @Title, @Body, @PostedAt);";

        announcement.AnnouncementId = ExecuteScalar<int>(sql,
            Parameter("@SocietyId", announcement.SocietyId),
            Parameter("@PostedByUserId", announcement.PostedByUserId),
            Parameter("@Title", announcement.Title),
            Parameter("@Body", announcement.Body),
            Parameter("@PostedAt", announcement.PostedAt));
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

    private List<T> Query<T>(string sql, Func<SqlDataReader, T> map, params SqlParameter[] parameters)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddRange(parameters);
        connection.Open();

        using var reader = command.ExecuteReader();
        var rows = new List<T>();
        while (reader.Read())
        {
            rows.Add(map(reader));
        }

        return rows;
    }

    private void Execute(string sql, params SqlParameter[] parameters)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddRange(parameters);
        connection.Open();
        command.ExecuteNonQuery();
    }

    private T ExecuteScalar<T>(string sql, params SqlParameter[] parameters)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddRange(parameters);
        connection.Open();
        var value = command.ExecuteScalar();
        return (T)Convert.ChangeType(value, typeof(T));
    }

    private static UserAccount MapUser(SqlDataReader reader)
    {
        return new UserAccount
        {
            UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
            FullName = reader.GetString(reader.GetOrdinal("FullName")),
            Email = reader.GetString(reader.GetOrdinal("Email")),
            PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
            Role = ReadEnum<UserRole>(reader, "Role"),
            IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
        };
    }

    private static Society MapSociety(SqlDataReader reader)
    {
        return new Society
        {
            SocietyId = reader.GetInt32(reader.GetOrdinal("SocietyId")),
            SocietyName = reader.GetString(reader.GetOrdinal("SocietyName")),
            Category = reader.GetString(reader.GetOrdinal("Category")),
            Description = reader.GetString(reader.GetOrdinal("Description")),
            HeadUserId = ReadNullableInt(reader, "HeadUserId"),
            Status = ReadEnum<SocietyStatus>(reader, "Status"),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
        };
    }

    private static Membership MapMembership(SqlDataReader reader)
    {
        return new Membership
        {
            MembershipId = reader.GetInt32(reader.GetOrdinal("MembershipId")),
            UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
            SocietyId = reader.GetInt32(reader.GetOrdinal("SocietyId")),
            Status = ReadEnum<MembershipStatus>(reader, "Status"),
            RoleInSociety = reader.GetString(reader.GetOrdinal("RoleInSociety")),
            RequestedAt = reader.GetDateTime(reader.GetOrdinal("RequestedAt")),
            ReviewedAt = ReadNullableDate(reader, "ReviewedAt")
        };
    }

    private static SocietyEvent MapEvent(SqlDataReader reader)
    {
        return new SocietyEvent
        {
            EventId = reader.GetInt32(reader.GetOrdinal("EventId")),
            SocietyId = reader.GetInt32(reader.GetOrdinal("SocietyId")),
            Title = reader.GetString(reader.GetOrdinal("Title")),
            Description = reader.GetString(reader.GetOrdinal("Description")),
            Venue = reader.GetString(reader.GetOrdinal("Venue")),
            StartsAt = reader.GetDateTime(reader.GetOrdinal("StartsAt")),
            Capacity = reader.GetInt32(reader.GetOrdinal("Capacity")),
            Status = ReadEnum<SocietyEventStatus>(reader, "Status"),
            ApprovedByAdminId = ReadNullableInt(reader, "ApprovedByAdminId"),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
        };
    }

    private static EventRegistration MapRegistration(SqlDataReader reader)
    {
        return new EventRegistration
        {
            RegistrationId = reader.GetInt32(reader.GetOrdinal("RegistrationId")),
            EventId = reader.GetInt32(reader.GetOrdinal("EventId")),
            UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
            TicketCode = reader.GetString(reader.GetOrdinal("TicketCode")),
            RegisteredAt = reader.GetDateTime(reader.GetOrdinal("RegisteredAt"))
        };
    }

    private static SocietyTask MapTask(SqlDataReader reader)
    {
        return new SocietyTask
        {
            TaskId = reader.GetInt32(reader.GetOrdinal("TaskId")),
            SocietyId = reader.GetInt32(reader.GetOrdinal("SocietyId")),
            AssignedToUserId = reader.GetInt32(reader.GetOrdinal("AssignedToUserId")),
            Title = reader.GetString(reader.GetOrdinal("Title")),
            Description = reader.GetString(reader.GetOrdinal("Description")),
            DueDate = reader.GetDateTime(reader.GetOrdinal("DueDate")),
            Status = ReadEnum<SocietyTaskStatus>(reader, "Status"),
            AssignedAt = reader.GetDateTime(reader.GetOrdinal("AssignedAt"))
        };
    }

    private static Announcement MapAnnouncement(SqlDataReader reader)
    {
        return new Announcement
        {
            AnnouncementId = reader.GetInt32(reader.GetOrdinal("AnnouncementId")),
            SocietyId = ReadNullableInt(reader, "SocietyId"),
            PostedByUserId = reader.GetInt32(reader.GetOrdinal("PostedByUserId")),
            Title = reader.GetString(reader.GetOrdinal("Title")),
            Body = reader.GetString(reader.GetOrdinal("Body")),
            PostedAt = reader.GetDateTime(reader.GetOrdinal("PostedAt"))
        };
    }

    private static SqlParameter Parameter(string name, object? value)
    {
        return new SqlParameter(name, value ?? DBNull.Value);
    }

    private static int? ReadNullableInt(SqlDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetInt32(ordinal);
    }

    private static DateTime? ReadNullableDate(SqlDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetDateTime(ordinal);
    }

    private static TEnum ReadEnum<TEnum>(SqlDataReader reader, string column) where TEnum : struct, Enum
    {
        return Enum.Parse<TEnum>(reader.GetString(reader.GetOrdinal(column)));
    }
}
