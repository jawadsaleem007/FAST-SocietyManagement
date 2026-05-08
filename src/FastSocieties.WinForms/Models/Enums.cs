namespace FastSocieties.WinForms.Models;

public enum UserRole
{
    Student,
    SocietyHead,
    Admin
}

public enum SocietyStatus
{
    Pending,
    Active,
    Suspended,
    Deleted
}

public enum MembershipStatus
{
    Pending,
    Approved,
    Rejected
}

public enum SocietyEventStatus
{
    Draft,
    PendingApproval,
    Approved,
    Cancelled
}

public enum SocietyTaskStatus
{
    Open,
    InProgress,
    Completed,
    Blocked
}
