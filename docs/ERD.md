# Entity Relationship Diagram

```mermaid
erDiagram
    USERS ||--o{ SOCIETIES : heads
    USERS ||--o{ MEMBERSHIPS : requests
    SOCIETIES ||--o{ MEMBERSHIPS : receives
    SOCIETIES ||--o{ SOCIETY_EVENTS : schedules
    USERS ||--o{ SOCIETY_EVENTS : approves
    SOCIETY_EVENTS ||--o{ EVENT_REGISTRATIONS : issues
    USERS ||--o{ EVENT_REGISTRATIONS : owns
    SOCIETIES ||--o{ SOCIETY_TASKS : contains
    USERS ||--o{ SOCIETY_TASKS : assigned
    SOCIETIES ||--o{ ANNOUNCEMENTS : publishes
    USERS ||--o{ ANNOUNCEMENTS : posts

    USERS {
        int UserId PK
        string FullName
        string Email UK
        string PasswordHash
        string Role
        bool IsActive
        datetime CreatedAt
    }

    SOCIETIES {
        int SocietyId PK
        string SocietyName UK
        string Category
        string Description
        int HeadUserId FK
        string Status
        datetime CreatedAt
    }

    MEMBERSHIPS {
        int MembershipId PK
        int UserId FK
        int SocietyId FK
        string Status
        string RoleInSociety
        datetime RequestedAt
        datetime ReviewedAt
    }

    SOCIETY_EVENTS {
        int EventId PK
        int SocietyId FK
        string Title
        string Description
        string Venue
        datetime StartsAt
        int Capacity
        string Status
        int ApprovedByAdminId FK
        datetime CreatedAt
    }

    EVENT_REGISTRATIONS {
        int RegistrationId PK
        int EventId FK
        int UserId FK
        string TicketCode UK
        datetime RegisteredAt
    }

    SOCIETY_TASKS {
        int TaskId PK
        int SocietyId FK
        int AssignedToUserId FK
        string Title
        string Description
        datetime DueDate
        string Status
        datetime AssignedAt
    }

    ANNOUNCEMENTS {
        int AnnouncementId PK
        int SocietyId FK
        int PostedByUserId FK
        string Title
        string Body
        datetime PostedAt
    }
```
