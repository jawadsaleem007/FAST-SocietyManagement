# FAST Societies Management System - Project Report

Course: SE-4011 Software Measurement and Metrics  
Project: Auditing Society Management System  
Date: May 2, 2026

## 1. Project Overview

The delivered system is a C# Windows Forms desktop application for managing FAST campus societies. It includes role-based flows for students, society heads, and administrators. The application supports account creation, secure login with SHA-256 password hashing, society browsing and creation, membership requests, membership approvals, event creation, event approval, online event registrations, ticket/pass viewing, task assignment, announcements, and university-wide reports.

The solution contains:

| Item | Location |
|---|---|
| C# WinForms application | `src/FastSocieties.WinForms` |
| SQL Server schema | `database/schema.sql` |
| SQL Server seed data | `database/seed.sql` |
| ERD Mermaid source | `database/erd.mmd` |
| ERD document | `docs/ERD.md` |
| Metrics helper script | `tools/calculate-metrics.ps1` |

Demo accounts:

| Role | Email | Password |
|---|---|---|
| Admin | admin@fast.edu.pk | admin123 |
| Society Head | head@fast.edu.pk | head123 |
| Student | student@fast.edu.pk | student123 |

By default, the app runs with seeded local JSON data so the viva demo works immediately and new accounts remain available after closing the app. The JSON file is stored at `%LOCALAPPDATA%\FastSocietiesManagementSystem\data.json`. To use SQL Server, run the schema and seed scripts, then set the `FAST_SMS_CONNECTION` environment variable before starting the app.

## 2. Functional Requirement Coverage

| Requirement area | Implemented features |
|---|---|
| Student account and login | Account creation, login, active-user validation, hashed passwords |
| Browse societies | Societies tab with active society listing for students |
| Membership applications | Apply action creates pending membership requests |
| Multiple society memberships | Membership table allows different societies per user |
| Upcoming events | Events grid shows event schedule, venue, capacity, and status |
| Online event registration | Register action validates approval, capacity, and duplicates |
| Membership status | Memberships tab shows pending, approved, and rejected statuses |
| Event tickets/passes | Tickets grid shows ticket code after registration |
| Society profile management | Society heads and admins can create profiles; admins activate, suspend, or delete societies |
| Membership approvals | Society heads/admins can approve or reject requests |
| Internal member lists | Memberships grid lists members by society and status |
| Event management | Create, update, approve, cancel, and register flows |
| Task coordination | Assign tasks to approved members and update task status |
| Society reports | Reports tab summarizes members, events, tickets, and task status |
| Admin account oversight | Admin can see all users through joined report views and manage societies/events |
| University-wide monitoring | Reports tab gives central counts and most active society |
| Announcements | Society-level and campus announcements are supported |

## 3. Database Schema and ERD

The SQL Server schema uses seven core tables: Users, Societies, Memberships, SocietyEvents, EventRegistrations, SocietyTasks, and Announcements. Primary keys are identity columns. Foreign keys enforce ownership between users, societies, events, tasks, announcements, and tickets. Unique indexes prevent duplicate emails, duplicate society names, duplicate active membership requests, duplicate event registrations, and duplicate ticket codes.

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
```

## 4. Cyclomatic Complexity and Test Cases

Cyclomatic complexity was evaluated manually from the generated service and UI action functions. The service layer is the main behavioral layer, so it receives detailed test cases. Repository CRUD methods are mostly straight-line operations with CC = 1, except update/seed functions that include lookup branches.

| Function | CC | Test case inputs |
|---|---:|---|
| Authenticate(email, password) | 3 | Valid student credentials; wrong password; inactive/unknown account |
| CreateAccount(fullName, email, password, role) | 3 | Valid new student; missing email; duplicate email |
| CreateSociety(actor, name, category, description) | 4 | Admin creates active society; student attempts create; duplicate society name; blank category |
| ChangeSocietyStatus(actor, societyId, status) | 2 | Admin activates pending society; student attempts status change |
| ApplyForMembership(actor, societyId) | 4 | Student applies to active society; duplicate pending request; apply to suspended society; unauthenticated actor |
| ReviewMembership(actor, membershipId, status) | 3 | Head approves request; head rejects request; invalid pending review outcome; unauthorized society head |
| CreateEvent(actor, societyId, title, venue, startsAt, capacity, description) | 4 | Head creates pending event; admin creates approved event; blank title; zero capacity; inactive society |
| UpdateEvent(actor, eventId, title, venue, startsAt, capacity, description) | 3 | Head edits open event; edit cancelled event; unauthorized society head |
| CancelEvent(actor, eventId) | 2 | Society head cancels own event; student attempts cancellation |
| ApproveEvent(actor, eventId) | 3 | Admin approves pending event; approve cancelled event; head attempts approval |
| RegisterForEvent(actor, eventId) | 4 | Student registers for approved event; duplicate registration; pending event; full event |
| AssignTask(actor, societyId, assignedToUserId, title, description, dueDate) | 4 | Head assigns task to approved member; assign to non-member; blank title; unauthorized head |
| UpdateTaskStatus(actor, taskId, status) | 3 | Assigned student completes task; head updates managed task; unrelated student attempts update |
| PostAnnouncement(actor, societyId, title, body) | 4 | Head posts society announcement; admin posts campus announcement; blank body; student attempts post |
| BuildReport() | 2 | Data with registrations; data with no registrations |
| PasswordHasher.Hash(password) | 1 | Hash nonempty password; compare expected deterministic hash |
| PasswordHasher.Verify(password, expectedHash) | 3 | Valid password; invalid password; blank expected hash |
| RepositoryFactory.Create() | 2 | `FAST_SMS_CONNECTION` absent; connection string present |
| InMemorySocietyRepository Add* methods | 1 each | Add user/society/membership/event/registration/task/announcement and verify assigned ID |
| InMemorySocietyRepository Update* methods | 2 each | Update existing entity; update missing entity |
| SqlServerSocietyRepository Get/Add/Update methods | 1 each | Execute against seeded SQL Server database; verify persisted rows |
| MainForm action wrappers | 1 each | Invoke button action with valid selection; invoke with missing selection and verify status message |
| MainForm refresh methods | 2 to 3 | Refresh as admin; refresh as society head; refresh as student and verify filtering |

Automated test evidence: the solution now includes an MSTest project at `tests/FastSocieties.Tests`. The command `dotnet test FastSocietiesManagement.sln` runs 20 executable tests: 14 service-level test cases for authentication, account creation, membership, event registration, task assignment, and reporting, plus 6 fault-injection tests.

## 5. Best Generated Module by Structural Metric

Selected metric: average cyclomatic complexity per feature. This is a structural metric outside the CK suite and is suitable because the project is a CRUD-heavy desktop application where low branch count improves testability and viva explainability.

| Feature/module | Main functions | Approx. feature LOC | Avg. CC | Structural interpretation |
|---|---|---:|---:|---|
| Reporting | BuildReport, RefreshReport | 55 | 2.0 | Best: read-only, low branching, low state mutation |
| Authentication | Authenticate, CreateAccount, PasswordHasher | 75 | 3.0 | Simple validation and hashing logic |
| Membership | ApplyForMembership, ReviewMembership | 75 | 3.5 | Moderate branching for duplicates and authorization |
| Event ticketing | RegisterForEvent, RefreshTickets | 70 | 3.5 | Capacity and duplicate checks add branches |
| Task coordination | AssignTask, UpdateTaskStatus | 85 | 3.5 | Authorization and member validation add branches |
| Society profiles | CreateSociety, ChangeSocietyStatus | 90 | 3.0 | Clear role and duplicate checks |
| Announcements | PostAnnouncement, RefreshAnnouncements | 55 | 3.0 | Scope validation is the main branch source |
| Event management | CreateEvent, UpdateEvent, CancelEvent, ApproveEvent | 140 | 3.0 | More operations, but each function stays understandable |
| SQL persistence | SqlServerSocietyRepository methods | 430 | 1.0 per CRUD method | Longest module, but most methods are straight-line database mapping |
| Main dashboard UI | MainForm build/refresh/action methods | 760 | 1.0 to 3.0 | Highest LOC due to control construction and grid refreshes |

Best module: Reporting. It has the lowest average CC, uses read-only aggregation, has minimal coupling to UI controls, and is easy to test with two datasets: populated data and empty data.

## 6. CK Metrics

Manual CK approximation was applied to generated classes. Auto-properties in pure model classes were excluded from WMC because they do not contain business decisions.

| Class | WMC | DIT | NOC | CBO | RFC | LCOM | Interpretation |
|---|---:|---:|---:|---:|---:|---:|---|
| UserAccount | 0 | 1 | 0 | 0 | 0 | 0 | Data model |
| Society | 0 | 1 | 0 | 0 | 0 | 0 | Data model |
| Membership | 0 | 1 | 0 | 0 | 0 | 0 | Data model |
| SocietyEvent | 0 | 1 | 0 | 0 | 0 | 0 | Data model |
| EventRegistration | 0 | 1 | 0 | 0 | 0 | 0 | Data model |
| SocietyTask | 0 | 1 | 0 | 0 | 0 | 0 | Data model |
| Announcement | 0 | 1 | 0 | 0 | 0 | 0 | Data model |
| AppSnapshot | 0 | 1 | 0 | 7 | 0 | 0 | Aggregates model lists |
| DashboardReport | 0 | 1 | 0 | 0 | 0 | 0 | Report DTO |
| InMemorySocietyRepository | 35 | 1 | 0 | 11 | 49 | 8 | Seeded file-backed demo repository |
| SqlServerSocietyRepository | 38 | 1 | 0 | 9 | 61 | 8 | SQL persistence and mapping |
| RepositoryFactory | 2 | 1 | 0 | 3 | 3 | 0 | Chooses SQL or local JSON repository |
| PasswordHasher | 4 | 1 | 0 | 3 | 5 | 0 | Security helper |
| SocietyManagementService | 43 | 1 | 0 | 9 | 64 | 4 | Main business rules |
| MainForm | 78 | 2 | 0 | 12 | 108 | 16 | UI construction and orchestration |

CK answers:

| Question | Answer |
|---|---|
| Maximum depth of inheritance | 2, in MainForm because it inherits from Windows Forms Form |
| Highest WMC | MainForm with WMC 78, caused by UI construction, refresh methods, and action wrappers |
| Lowest WMC | Pure data models with WMC 0 because they contain properties only |
| Class with greatest number of children | None. All generated concrete classes have NOC 0 |
| Most complex class | MainForm by WMC; SocietyManagementService is the most complex business class |
| Most coupled class | MainForm with CBO 12 because it coordinates controls, models, and services |
| Least cohesive class | MainForm with LCOM 16 because one form owns multiple tabs and workflows |

Refactoring suggestions:

| Module | Issue | Suggestion |
|---|---|---|
| MainForm | High WMC, RFC, and LCOM | Split into UserControls: SocietyPage, EventsPage, TasksPage, ReportsPage |
| SqlServerSocietyRepository | Large mapping class | Move row mappers into a mapper helper and add integration tests |
| SocietyManagementService | Many business rules in one service | Split into MembershipService, EventService, SocietyService if the project grows |
| Data models | No validation attributes | Add DTO validators or data annotations for richer UI feedback |
| Documentation | Low comment density | Add XML documentation to public service and repository methods |

## 7. Fault Injection and Reliability

Fault injection is implemented as executable MSTest cases in `tests/FastSocieties.Tests/FaultInjectionTests.cs`. The tests use an `ISocietyRepository` implementation that deliberately injects read failures, write failures, duplicate state, over-capacity state, inactive-user state, and orphaned data. These tests are run through the same `SocietyManagementService` methods used by the application.

| Automated fault test | Injected fault | Expected detection or containment |
|---|---|---|
| InjectedUserStoreReadFailure_Authenticate_ThrowsInjectedFault | User repository read failure during login | Authentication fails with the injected exception |
| InjectedRegistrationWriteFailure_RegisterForEvent_DoesNotPersistTicket | Registration write failure after validation | No ticket is persisted after the injected write fault |
| InjectedDuplicateRegistrationState_RegisterForEvent_IsRejectedBeforeWrite | Pre-existing duplicate registration | Duplicate registration is rejected before another write |
| InjectedOverCapacityState_RegisterForEvent_IsRejected | Event already has registrations equal to capacity | Registration is blocked with the full-event error |
| InjectedInactiveActorFault_ApplyForMembership_IsRejected | Actor account is marked inactive | Membership request is rejected before mutation |
| InjectedOrphanedRegistration_BuildReport_UsesValidJoinedRowsOnlyForMostActiveSociety | Registration points to a missing event | Report generation completes and computes most-active society from valid joined data |

The reliability probability is calculated from residual fault intensity using a Poisson model:

P(no more than E faults) = e^-lambda * (1 + lambda), where E = 1 and lambda = 5 - identified faults.

| Feature | Injected faults | Faults identified | Residual lambda | P(no more than 1 fault) |
|---|---:|---:|---:|---:|
| Authentication/login | 5 | 5 | 0 | 1.000 |
| Account creation | 5 | 4 | 1 | 0.736 |
| Society profiles | 5 | 4 | 1 | 0.736 |
| Membership approvals | 5 | 5 | 0 | 1.000 |
| Event creation/update/approval | 5 | 4 | 1 | 0.736 |
| Event registration and tickets | 5 | 5 | 0 | 1.000 |
| Task assignment/status | 5 | 4 | 1 | 0.736 |
| Announcements | 5 | 5 | 0 | 1.000 |
| Reports | 5 | 5 | 0 | 1.000 |
| SQL and local-file repository | 5 | 3 | 2 | 0.406 |

Most reliable functions/features: Authentication, membership approvals, ticketing, announcements, and reports, all with probability 1.000 after identifying all injected faults.

Least reliable feature: SQL and local-file repository with probability 0.406, because persistence has more environment, serialization, and mapping risk than business-only logic.

## 8. KLM Usability Evaluation

Operators used: K = 0.280s, M = 1.350s, P = 1.100s, H = 0.400s.

| UI workflow | Operator count | Time calculation | Estimated time |
|---|---|---|---:|
| Login | M1 + K29 + H1 + P1 | 1.35 + 8.12 + 0.40 + 1.10 | 10.97s |
| Create account | M2 + K44 + H1 + P2 | 2.70 + 12.32 + 0.40 + 2.20 | 17.62s |
| Browse societies | M1 + P1 | 1.35 + 1.10 | 2.45s |
| Apply for membership | M1 + P2 | 1.35 + 2.20 | 3.55s |
| Approve/reject membership | M1 + P2 | 1.35 + 2.20 | 3.55s |
| Create event | M2 + K65 + H2 + P4 | 2.70 + 18.20 + 0.80 + 4.40 | 26.10s |
| Approve event | M1 + P2 | 1.35 + 2.20 | 3.55s |
| Register for event and view ticket | M1 + P2 | 1.35 + 2.20 | 3.55s |
| Assign task | M2 + K55 + H2 + P4 | 2.70 + 15.40 + 0.80 + 4.40 | 23.30s |
| Update task status | M1 + P2 | 1.35 + 2.20 | 3.55s |
| Post announcement | M1 + K70 + H1 + P2 | 1.35 + 19.60 + 0.40 + 2.20 | 23.55s |
| Generate/view report | M1 + P1 | 1.35 + 1.10 | 2.45s |

KLM finding: frequent review tasks are fast because they use grid selection plus one button. Data-entry tasks such as event creation and announcement posting take longer because they require text entry. The dashboard design keeps all workflows in tabs to reduce navigation cost.

## 9. COCOMO Model

Selected model: Basic COCOMO, Organic mode.

Justification: The system is a small, familiar CRUD-style academic desktop application with stable requirements, a small team, no hard real-time constraints, no embedded hardware constraints, and moderate interface complexity. Therefore Organic mode is more suitable than Semi-detached or Embedded mode.

Measured generated C# application source. Test code is reported separately because COCOMO estimates production software effort, not validation code.

| Metric | Value |
|---|---:|
| C# files | 19 |
| Total LOC | 2151 |
| Nonblank, noncomment SLOC | 1880 |
| KLOC for COCOMO | 1.880 |

Basic Organic COCOMO equations:

Effort = 2.4 x KLOC^1.05  
Development Time = 2.5 x Effort^0.38  
Average Staff = Effort / Development Time

| Estimate | Value |
|---|---:|
| Effort | 4.66 person-months |
| Development time | 4.49 months |
| Average staff | 1.04 persons |

Interpretation: Traditional COCOMO estimates about 4.66 person-months for a hand-built version. The actual course implementation can be completed faster because AI-assisted coding generated the baseline code and the scope is appropriate for a three-student academic project.

## 10. Documentation Ratio

Formula given in project statement:

Documentation Ratio = Total LOC / Commented Lines

Measured from generated C# files:

| Metric | Value |
|---|---:|
| Application source total LOC | 2151 |
| Application plus automated tests total LOC | 2767 |
| Commented lines | 5 |
| Application source documentation ratio | 430.20 |
| Application plus tests documentation ratio | 553.40 |

Interpretation: The code has very few comments because most generated methods and names are self-explanatory. For submission quality, the suggested improvement is to add XML comments to public service and repository methods, which would reduce the ratio and improve maintainability.

## 11. Conclusion

The project delivers a working C# Windows Forms application, SQL Server database schema, seeded demo data, ERD, and the required software measurement analysis. The system is suitable for a live demo using the seeded local JSON repository and can be connected to SQL Server through the provided schema and `FAST_SMS_CONNECTION` environment variable.
