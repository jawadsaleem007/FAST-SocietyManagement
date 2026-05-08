using FastSocieties.WinForms.Data;
using FastSocieties.WinForms.Models;
using FastSocieties.WinForms.Services;

namespace FastSocieties.WinForms;

public sealed class MainForm : Form
{
    private readonly SocietyManagementService _service;
    private AppSnapshot _snapshot = new();
    private UserAccount? _currentUser;

    private readonly TextBox _emailBox = new() { Width = 190, Text = "student@fast.edu.pk" };
    private readonly TextBox _passwordBox = new() { Width = 150, Text = "student123", UseSystemPasswordChar = true };
    private readonly TextBox _nameBox = new() { Width = 170, Text = "New Student" };
    private readonly ComboBox _roleBox = Combo();
    private readonly Label _sessionLabel = new() { AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
    private readonly Label _statusLabel = new() { AutoSize = true, Dock = DockStyle.Fill };

    private readonly DataGridView _societiesGrid = Grid();
    private readonly TextBox _societyNameBox = new() { Width = 160 };
    private readonly TextBox _societyCategoryBox = new() { Width = 130 };
    private readonly TextBox _societyDescriptionBox = new() { Width = 300 };

    private readonly DataGridView _membershipsGrid = Grid();
    private readonly DataGridView _eventsGrid = Grid();
    private readonly DataGridView _ticketsGrid = Grid();
    private readonly ComboBox _eventSocietyBox = Combo();
    private readonly TextBox _eventTitleBox = new() { Width = 160 };
    private readonly TextBox _eventVenueBox = new() { Width = 130 };
    private readonly DateTimePicker _eventDateBox = new() { Width = 170, Format = DateTimePickerFormat.Custom, CustomFormat = "dd-MMM-yyyy hh:mm tt" };
    private readonly NumericUpDown _eventCapacityBox = new() { Width = 70, Minimum = 1, Maximum = 1000, Value = 50 };
    private readonly TextBox _eventDescriptionBox = new() { Width = 260 };

    private readonly DataGridView _tasksGrid = Grid();
    private readonly ComboBox _taskSocietyBox = Combo();
    private readonly ComboBox _taskMemberBox = Combo();
    private readonly TextBox _taskTitleBox = new() { Width = 170 };
    private readonly TextBox _taskDescriptionBox = new() { Width = 260 };
    private readonly DateTimePicker _taskDueDateBox = new() { Width = 150, Format = DateTimePickerFormat.Short };
    private readonly ComboBox _taskStatusBox = Combo();

    private readonly DataGridView _announcementsGrid = Grid();
    private readonly ComboBox _announcementSocietyBox = Combo();
    private readonly TextBox _announcementTitleBox = new() { Width = 180 };
    private readonly TextBox _announcementBodyBox = new() { Width = 360 };
    private readonly TextBox _reportBox = new() { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Font = new Font("Consolas", 10F) };

    public MainForm()
    {
        _service = new SocietyManagementService(RepositoryFactory.Create());
        Text = "FAST Societies Management System";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1180, 760);
        Size = new Size(1280, 820);

        BuildLayout();
        _roleBox.DataSource = Enum.GetValues<UserRole>();
        _taskStatusBox.DataSource = Enum.GetValues<SocietyTaskStatus>();
        RefreshAll();
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(10)
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        Controls.Add(root);

        root.Controls.Add(BuildSessionPanel(), 0, 0);

        var tabs = new TabControl { Dock = DockStyle.Fill };
        tabs.TabPages.Add(BuildSocietiesPage());
        tabs.TabPages.Add(BuildMembershipsPage());
        tabs.TabPages.Add(BuildEventsPage());
        tabs.TabPages.Add(BuildTasksPage());
        tabs.TabPages.Add(BuildAnnouncementsPage());
        tabs.TabPages.Add(BuildReportsPage());
        root.Controls.Add(tabs, 0, 1);

        _statusLabel.Text = "Ready";
        root.Controls.Add(_statusLabel, 0, 2);
    }

    private Control BuildSessionPanel()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        _sessionLabel.Text = "Not signed in";
        panel.Controls.Add(_sessionLabel, 0, 0);

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = true,
            AutoScroll = true
        };
        AddField(actions, "Email", _emailBox);
        AddField(actions, "Password", _passwordBox);
        actions.Controls.Add(ActionButton("Log in", (_, _) => ExecuteAction("Signed in.", Login)));
        AddField(actions, "Full name", _nameBox);
        AddField(actions, "Role", _roleBox);
        actions.Controls.Add(ActionButton("Create account", (_, _) => ExecuteAction("Account created.", CreateAccount)));
        actions.Controls.Add(ActionButton("Refresh", (_, _) => ExecuteAction("Data refreshed.", RefreshAll)));
        panel.Controls.Add(actions, 0, 1);

        return panel;
    }

    private TabPage BuildSocietiesPage()
    {
        var page = Page("Societies");
        var layout = PageLayout();
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 86));
        layout.Controls.Add(_societiesGrid, 0, 0);

        var actions = ActionPanel();
        AddField(actions, "Name", _societyNameBox);
        AddField(actions, "Category", _societyCategoryBox);
        AddField(actions, "Description", _societyDescriptionBox);
        actions.Controls.Add(ActionButton("Apply", (_, _) => ExecuteAction("Membership application submitted.", ApplyForMembership)));
        actions.Controls.Add(ActionButton("Create", (_, _) => ExecuteAction("Society profile created.", CreateSociety)));
        actions.Controls.Add(ActionButton("Activate", (_, _) => ExecuteAction("Society activated.", () => ChangeSelectedSociety(SocietyStatus.Active))));
        actions.Controls.Add(ActionButton("Suspend", (_, _) => ExecuteAction("Society suspended.", () => ChangeSelectedSociety(SocietyStatus.Suspended))));
        actions.Controls.Add(ActionButton("Delete", (_, _) => ExecuteAction("Society marked deleted.", () => ChangeSelectedSociety(SocietyStatus.Deleted))));
        layout.Controls.Add(actions, 0, 1);
        page.Controls.Add(layout);
        return page;
    }

    private TabPage BuildMembershipsPage()
    {
        var page = Page("Memberships");
        var layout = PageLayout();
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        layout.Controls.Add(_membershipsGrid, 0, 0);

        var actions = ActionPanel();
        actions.Controls.Add(ActionButton("Approve", (_, _) => ExecuteAction("Membership approved.", () => ReviewSelectedMembership(MembershipStatus.Approved))));
        actions.Controls.Add(ActionButton("Reject", (_, _) => ExecuteAction("Membership rejected.", () => ReviewSelectedMembership(MembershipStatus.Rejected))));
        layout.Controls.Add(actions, 0, 1);
        page.Controls.Add(layout);
        return page;
    }

    private TabPage BuildEventsPage()
    {
        var page = Page("Events & Tickets");
        var layout = PageLayout();
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 86));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        layout.Controls.Add(_eventsGrid, 0, 0);

        var actions = ActionPanel();
        AddField(actions, "Society", _eventSocietyBox);
        AddField(actions, "Title", _eventTitleBox);
        AddField(actions, "Venue", _eventVenueBox);
        AddField(actions, "Starts", _eventDateBox);
        AddField(actions, "Seats", _eventCapacityBox);
        AddField(actions, "Details", _eventDescriptionBox);
        actions.Controls.Add(ActionButton("Create", (_, _) => ExecuteAction("Event created.", CreateEvent)));
        actions.Controls.Add(ActionButton("Update", (_, _) => ExecuteAction("Event updated.", UpdateSelectedEvent)));
        actions.Controls.Add(ActionButton("Approve", (_, _) => ExecuteAction("Event approved.", ApproveSelectedEvent)));
        actions.Controls.Add(ActionButton("Cancel", (_, _) => ExecuteAction("Event cancelled.", CancelSelectedEvent)));
        actions.Controls.Add(ActionButton("Register", (_, _) => ExecuteAction("Event registration completed.", RegisterForSelectedEvent)));
        layout.Controls.Add(actions, 0, 1);
        layout.Controls.Add(_ticketsGrid, 0, 2);
        page.Controls.Add(layout);
        return page;
    }

    private TabPage BuildTasksPage()
    {
        var page = Page("Tasks");
        var layout = PageLayout();
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 86));
        layout.Controls.Add(_tasksGrid, 0, 0);

        var actions = ActionPanel();
        AddField(actions, "Society", _taskSocietyBox);
        AddField(actions, "Member", _taskMemberBox);
        AddField(actions, "Title", _taskTitleBox);
        AddField(actions, "Details", _taskDescriptionBox);
        AddField(actions, "Due", _taskDueDateBox);
        AddField(actions, "Status", _taskStatusBox);
        actions.Controls.Add(ActionButton("Assign", (_, _) => ExecuteAction("Task assigned.", AssignTask)));
        actions.Controls.Add(ActionButton("Update status", (_, _) => ExecuteAction("Task status updated.", UpdateSelectedTaskStatus)));
        layout.Controls.Add(actions, 0, 1);
        page.Controls.Add(layout);
        return page;
    }

    private TabPage BuildAnnouncementsPage()
    {
        var page = Page("Announcements");
        var layout = PageLayout();
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        layout.Controls.Add(_announcementsGrid, 0, 0);

        var actions = ActionPanel();
        AddField(actions, "Scope", _announcementSocietyBox);
        AddField(actions, "Title", _announcementTitleBox);
        AddField(actions, "Message", _announcementBodyBox);
        actions.Controls.Add(ActionButton("Post", (_, _) => ExecuteAction("Announcement posted.", PostAnnouncement)));
        layout.Controls.Add(actions, 0, 1);
        page.Controls.Add(layout);
        return page;
    }

    private TabPage BuildReportsPage()
    {
        var page = Page("Reports");
        page.Controls.Add(_reportBox);
        return page;
    }

    private void Login()
    {
        _currentUser = _service.Authenticate(_emailBox.Text, _passwordBox.Text);
        RefreshAll();
    }

    private void CreateAccount()
    {
        var role = _roleBox.SelectedItem is UserRole selectedRole ? selectedRole : UserRole.Student;
        _currentUser = _service.CreateAccount(_nameBox.Text, _emailBox.Text, _passwordBox.Text, role);
        RefreshAll();
    }

    private void ApplyForMembership()
    {
        _service.ApplyForMembership(RequireUser(), SelectedId(_societiesGrid, "SocietyId"));
        RefreshAll();
    }

    private void CreateSociety()
    {
        _service.CreateSociety(RequireUser(), _societyNameBox.Text, _societyCategoryBox.Text, _societyDescriptionBox.Text);
        RefreshAll();
    }

    private void ChangeSelectedSociety(SocietyStatus status)
    {
        _service.ChangeSocietyStatus(RequireUser(), SelectedId(_societiesGrid, "SocietyId"), status);
        RefreshAll();
    }

    private void ReviewSelectedMembership(MembershipStatus status)
    {
        _service.ReviewMembership(RequireUser(), SelectedId(_membershipsGrid, "MembershipId"), status);
        RefreshAll();
    }

    private void CreateEvent()
    {
        _service.CreateEvent(
            RequireUser(),
            SelectedComboId(_eventSocietyBox),
            _eventTitleBox.Text,
            _eventVenueBox.Text,
            _eventDateBox.Value,
            Convert.ToInt32(_eventCapacityBox.Value),
            _eventDescriptionBox.Text);
        RefreshAll();
    }

    private void UpdateSelectedEvent()
    {
        _service.UpdateEvent(
            RequireUser(),
            SelectedId(_eventsGrid, "EventId"),
            _eventTitleBox.Text,
            _eventVenueBox.Text,
            _eventDateBox.Value,
            Convert.ToInt32(_eventCapacityBox.Value),
            _eventDescriptionBox.Text);
        RefreshAll();
    }

    private void ApproveSelectedEvent()
    {
        _service.ApproveEvent(RequireUser(), SelectedId(_eventsGrid, "EventId"));
        RefreshAll();
    }

    private void CancelSelectedEvent()
    {
        _service.CancelEvent(RequireUser(), SelectedId(_eventsGrid, "EventId"));
        RefreshAll();
    }

    private void RegisterForSelectedEvent()
    {
        _service.RegisterForEvent(RequireUser(), SelectedId(_eventsGrid, "EventId"));
        RefreshAll();
    }

    private void AssignTask()
    {
        _service.AssignTask(
            RequireUser(),
            SelectedComboId(_taskSocietyBox),
            SelectedComboId(_taskMemberBox),
            _taskTitleBox.Text,
            _taskDescriptionBox.Text,
            _taskDueDateBox.Value);
        RefreshAll();
    }

    private void UpdateSelectedTaskStatus()
    {
        var status = _taskStatusBox.SelectedItem is SocietyTaskStatus selectedStatus ? selectedStatus : SocietyTaskStatus.Open;
        _service.UpdateTaskStatus(RequireUser(), SelectedId(_tasksGrid, "TaskId"), status);
        RefreshAll();
    }

    private void PostAnnouncement()
    {
        var societyId = SelectedComboId(_announcementSocietyBox);
        _service.PostAnnouncement(RequireUser(), societyId == 0 ? null : societyId, _announcementTitleBox.Text, _announcementBodyBox.Text);
        RefreshAll();
    }

    private void RefreshAll()
    {
        _snapshot = _service.GetSnapshot();
        RefreshSession();
        RefreshCombos();
        RefreshSocieties();
        RefreshMemberships();
        RefreshEvents();
        RefreshTickets();
        RefreshTasks();
        RefreshAnnouncements();
        RefreshReport();
    }

    private void RefreshSession()
    {
        _sessionLabel.Text = _currentUser is null
            ? "Not signed in"
            : $"Signed in as {_currentUser.FullName} ({_currentUser.Role})";
    }

    private void RefreshCombos()
    {
        var manageableSocieties = _snapshot.Societies
            .Where(society => society.Status == SocietyStatus.Active && CanManageSociety(society.SocietyId))
            .Select(society => new ComboItem(society.SocietyId, society.SocietyName))
            .ToList();

        var activeSocieties = _snapshot.Societies
            .Where(society => society.Status == SocietyStatus.Active)
            .Select(society => new ComboItem(society.SocietyId, society.SocietyName))
            .ToList();

        SetComboItems(_eventSocietyBox, manageableSocieties.Count > 0 ? manageableSocieties : activeSocieties);
        SetComboItems(_taskSocietyBox, manageableSocieties.Count > 0 ? manageableSocieties : activeSocieties);
        SetComboItems(_taskMemberBox, _snapshot.Users.Where(user => user.IsActive).Select(user => new ComboItem(user.UserId, user.FullName)).ToList());

        var announcementItems = new List<ComboItem> { new(0, "Campus") };
        announcementItems.AddRange(manageableSocieties.Count > 0 ? manageableSocieties : activeSocieties);
        SetComboItems(_announcementSocietyBox, announcementItems);
    }

    private void RefreshSocieties()
    {
        var rows = _snapshot.Societies
            .Where(society => _currentUser?.Role != UserRole.Student || society.Status == SocietyStatus.Active)
            .Select(society => new
            {
                society.SocietyId,
                society.SocietyName,
                society.Category,
                Head = NameOf(society.HeadUserId),
                society.Status,
                Created = society.CreatedAt.ToString("dd-MMM-yyyy"),
                society.Description
            })
            .ToList();
        _societiesGrid.DataSource = rows;
    }

    private void RefreshMemberships()
    {
        var memberships = _snapshot.Memberships.AsEnumerable();
        if (_currentUser?.Role == UserRole.Student)
        {
            memberships = memberships.Where(membership => membership.UserId == _currentUser.UserId);
        }
        else if (_currentUser?.Role == UserRole.SocietyHead)
        {
            memberships = memberships.Where(membership => CanManageSociety(membership.SocietyId));
        }

        _membershipsGrid.DataSource = memberships.Select(membership => new
        {
            membership.MembershipId,
            Student = NameOf(membership.UserId),
            Society = SocietyName(membership.SocietyId),
            membership.Status,
            membership.RoleInSociety,
            Requested = membership.RequestedAt.ToString("dd-MMM-yyyy"),
            Reviewed = membership.ReviewedAt?.ToString("dd-MMM-yyyy") ?? ""
        }).ToList();
    }

    private void RefreshEvents()
    {
        var events = _snapshot.Events.AsEnumerable();
        if (_currentUser?.Role == UserRole.Student)
        {
            events = events.Where(societyEvent => societyEvent.Status is SocietyEventStatus.Approved or SocietyEventStatus.PendingApproval);
        }

        _eventsGrid.DataSource = events.Select(societyEvent => new
        {
            societyEvent.EventId,
            Society = SocietyName(societyEvent.SocietyId),
            societyEvent.Title,
            societyEvent.Venue,
            Starts = societyEvent.StartsAt.ToString("dd-MMM-yyyy hh:mm tt"),
            societyEvent.Capacity,
            Registered = _snapshot.Registrations.Count(registration => registration.EventId == societyEvent.EventId),
            societyEvent.Status,
            societyEvent.Description
        }).ToList();
    }

    private void RefreshTickets()
    {
        var registrations = _snapshot.Registrations.AsEnumerable();
        if (_currentUser?.Role != UserRole.Admin)
        {
            registrations = registrations.Where(registration => registration.UserId == _currentUser?.UserId);
        }

        _ticketsGrid.DataSource = registrations.Select(registration =>
        {
            var societyEvent = _snapshot.Events.FirstOrDefault(item => item.EventId == registration.EventId);
            return new
            {
                registration.RegistrationId,
                Student = NameOf(registration.UserId),
                Event = societyEvent?.Title ?? "Unknown",
                Society = societyEvent is null ? "Unknown" : SocietyName(societyEvent.SocietyId),
                registration.TicketCode,
                Registered = registration.RegisteredAt.ToString("dd-MMM-yyyy hh:mm tt")
            };
        }).ToList();
    }

    private void RefreshTasks()
    {
        var tasks = _snapshot.Tasks.AsEnumerable();
        if (_currentUser?.Role == UserRole.Student)
        {
            tasks = tasks.Where(task => task.AssignedToUserId == _currentUser.UserId);
        }
        else if (_currentUser?.Role == UserRole.SocietyHead)
        {
            tasks = tasks.Where(task => CanManageSociety(task.SocietyId));
        }

        _tasksGrid.DataSource = tasks.Select(task => new
        {
            task.TaskId,
            Society = SocietyName(task.SocietyId),
            AssignedTo = NameOf(task.AssignedToUserId),
            task.Title,
            Due = task.DueDate.ToString("dd-MMM-yyyy"),
            task.Status,
            task.Description
        }).ToList();
    }

    private void RefreshAnnouncements()
    {
        _announcementsGrid.DataSource = _snapshot.Announcements.Select(announcement => new
        {
            announcement.AnnouncementId,
            Scope = announcement.SocietyId.HasValue ? SocietyName(announcement.SocietyId.Value) : "Campus",
            PostedBy = NameOf(announcement.PostedByUserId),
            announcement.Title,
            announcement.Body,
            Posted = announcement.PostedAt.ToString("dd-MMM-yyyy hh:mm tt")
        }).ToList();
    }

    private void RefreshReport()
    {
        var report = _service.BuildReport();
        _reportBox.Text =
            $"University-wide report{Environment.NewLine}" +
            $"Students:              {report.TotalStudents}{Environment.NewLine}" +
            $"Active societies:      {report.ActiveSocieties}{Environment.NewLine}" +
            $"Pending societies:     {report.PendingSocieties}{Environment.NewLine}" +
            $"Pending memberships:   {report.PendingMemberships}{Environment.NewLine}" +
            $"Approved events:       {report.ApprovedEvents}{Environment.NewLine}" +
            $"Pending events:        {report.PendingEvents}{Environment.NewLine}" +
            $"Open tasks:            {report.OpenTasks}{Environment.NewLine}" +
            $"Issued tickets:        {report.TicketCount}{Environment.NewLine}" +
            $"Most active society:   {report.MostActiveSociety}{Environment.NewLine}{Environment.NewLine}" +
            "Seed accounts for demo:" + Environment.NewLine +
            "admin@fast.edu.pk / admin123" + Environment.NewLine +
            "head@fast.edu.pk / head123" + Environment.NewLine +
            "student@fast.edu.pk / student123";
    }

    private bool CanManageSociety(int societyId)
    {
        if (_currentUser?.Role == UserRole.Admin)
        {
            return true;
        }

        var society = _snapshot.Societies.FirstOrDefault(item => item.SocietyId == societyId);
        return _currentUser?.Role == UserRole.SocietyHead && society?.HeadUserId == _currentUser.UserId;
    }

    private string NameOf(int? userId)
    {
        if (!userId.HasValue)
        {
            return "Unassigned";
        }

        return _snapshot.Users.FirstOrDefault(user => user.UserId == userId.Value)?.FullName ?? "Unknown";
    }

    private string SocietyName(int societyId)
    {
        return _snapshot.Societies.FirstOrDefault(society => society.SocietyId == societyId)?.SocietyName ?? "Unknown";
    }

    private UserAccount RequireUser()
    {
        return _currentUser ?? throw new InvalidOperationException("Please log in first.");
    }

    private static int SelectedId(DataGridView grid, string columnName)
    {
        if (grid.CurrentRow is null || !grid.Columns.Contains(columnName))
        {
            throw new InvalidOperationException("Select a row first.");
        }

        return Convert.ToInt32(grid.CurrentRow.Cells[columnName].Value);
    }

    private static int SelectedComboId(ComboBox combo)
    {
        return combo.SelectedItem is ComboItem item
            ? item.Id
            : throw new InvalidOperationException("Select an item first.");
    }

    private void ExecuteAction(string successMessage, Action action)
    {
        try
        {
            action();
            SetStatus(successMessage);
        }
        catch (Exception ex)
        {
            SetStatus(ex.Message);
        }
    }

    private void SetStatus(string message)
    {
        _statusLabel.Text = $"{DateTime.Now:hh:mm:ss tt} - {message}";
    }

    private static void SetComboItems(ComboBox combo, List<ComboItem> items)
    {
        combo.DataSource = null;
        combo.DataSource = items;
    }

    private static TabPage Page(string title)
    {
        return new TabPage(title) { Padding = new Padding(8) };
    }

    private static TableLayoutPanel PageLayout()
    {
        return new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };
    }

    private static FlowLayoutPanel ActionPanel()
    {
        return new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = true,
            AutoScroll = true,
            Padding = new Padding(0, 8, 0, 0)
        };
    }

    private static Button ActionButton(string text, EventHandler handler)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            Height = 30,
            Margin = new Padding(8, 4, 0, 4)
        };
        button.Click += handler;
        return button;
    }

    private static void AddField(FlowLayoutPanel panel, string label, Control control)
    {
        panel.Controls.Add(new Label
        {
            Text = label,
            AutoSize = true,
            Margin = new Padding(10, 9, 2, 0)
        });
        control.Margin = new Padding(0, 5, 8, 4);
        panel.Controls.Add(control);
    }

    private static DataGridView Grid()
    {
        return new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            RowHeadersVisible = false
        };
    }

    private static ComboBox Combo()
    {
        return new ComboBox
        {
            Width = 150,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
    }

    private sealed record ComboItem(int Id, string Text)
    {
        public override string ToString() => Text;
    }
}
