using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public class NavItem
    {
        public string Title { get; set; } = string.Empty;
        public string Icon { get; set; } = "CircleOutline";
        public string PageType { get; set; } = string.Empty;
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        public event EventHandler? CanExecuteChanged;

        public RelayCommand(Action<object?> execute) => _execute = execute;
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => _execute(parameter);
    }

    public partial class MainShell : Window, INotifyPropertyChanged
    {
        private int _userId;
        private int _referenceId;
        private string _role;
        private string _currentUserName = string.Empty;
        private string _activeYearText = string.Empty;
        private string _profileImageSource = string.Empty;

        public string AppSettingsName => AppSettings.Instance.SchoolName;
        public string CurrentRole => _role;
        public string CurrentUserName
        {
            get => _currentUserName;
            set { _currentUserName = value; OnPropertyChanged(); }
        }
        public string ActiveYearText
        {
            get => _activeYearText;
            set { _activeYearText = value; OnPropertyChanged(); }
        }
        public string ProfileImageSource
        {
            get => _profileImageSource;
            set { _profileImageSource = value; OnPropertyChanged(); }
        }

        public ObservableCollection<NavItem> NavItems { get; set; } = new();

        public ICommand NavigateCommand { get; }
        public ICommand LogoutCommand { get; }

        public MainShell(int userId, string role)
        {
            InitializeComponent();
            _userId = userId;
            _role = role;

            NavigateCommand = new RelayCommand(OnNavigate);
            LogoutCommand = new RelayCommand(OnLogout);

            DataContext = this;
            Loaded += MainShell_Loaded;
        }

        private void MainShell_Loaded(object sender, RoutedEventArgs e)
        {
            LoadUserInfo();
            LoadActiveYear();
            BuildDynamicSidebar();
            
            // Navigate to default page
            if (NavItems.Count > 0)
                OnNavigate(NavItems[0].PageType);
        }

        private void LoadUserInfo()
        {
            try
            {
                using var con = DatabaseHelper.OpenConnection();
                var cmd = new SqlCommand("SELECT Username, Role, ReferenceID FROM dbo.UserTable WHERE UserID = @Id", con);
                cmd.Parameters.AddWithValue("@Id", _userId);
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string username = reader["Username"].ToString()!;
                    string role = reader["Role"].ToString()!;
                    _referenceId = reader["ReferenceID"] != DBNull.Value ? Convert.ToInt32(reader["ReferenceID"]) : 0;
                    
                    reader.Close();
                    
                    if (role == "Student" && _referenceId > 0)
                    {
                        var pCmd = new SqlCommand("SELECT FullName, PhotoPath FROM dbo.StudentTable WHERE StudentID = @RefId", con);
                        pCmd.Parameters.AddWithValue("@RefId", _referenceId);
                        using var sReader = pCmd.ExecuteReader();
                        if (sReader.Read())
                        {
                            CurrentUserName = sReader["FullName"].ToString()!;
                            var path = sReader["PhotoPath"]?.ToString();
                            if (!string.IsNullOrEmpty(path))
                            {
                                string resolved = DatabaseHelper.ResolveAppFilePath(path);
                                if (System.IO.File.Exists(resolved))
                                {
                                    ProfileImageSource = resolved;
                                }
                            }
                        }
                        else { CurrentUserName = username; }
                    }
                    else if (role == "Teacher" && _referenceId > 0)
                    {
                        var pCmd = new SqlCommand("SELECT FullName, PhotoPath FROM dbo.TeacherTable WHERE TeacherID = @RefId", con);
                        pCmd.Parameters.AddWithValue("@RefId", _referenceId);
                        using var tReader = pCmd.ExecuteReader();
                        if (tReader.Read())
                        {
                            CurrentUserName = tReader["FullName"].ToString()!;
                            var path = tReader["PhotoPath"]?.ToString();
                            if (!string.IsNullOrEmpty(path))
                            {
                                string resolved = DatabaseHelper.ResolveAppFilePath(path);
                                if (System.IO.File.Exists(resolved))
                                {
                                    ProfileImageSource = resolved;
                                }
                            }
                        }
                        else { CurrentUserName = username; }
                    }
                    else
                    {
                        CurrentUserName = username; // Admin or others
                    }
                }
            }
            catch { CurrentUserName = "User"; }
        }

        private void LoadActiveYear()
        {
            try
            {
                using var con = DatabaseHelper.OpenConnection();
                var cmd = new SqlCommand("SELECT StartDate, EndDate FROM dbo.AcademicYearTable WHERE IsActive = 1", con);
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    var start = reader.GetDateTime(0).ToString("yyyy");
                    var end = reader.GetDateTime(1).ToString("yy");
                    ActiveYearText = $"Year: {start}-{end}";
                }
                else
                {
                    ActiveYearText = "No Active Year";
                }
            }
            catch { ActiveYearText = "Year: N/A"; }
        }

        private void BuildDynamicSidebar()
        {
            // In a fully dynamic setup, we query the DB permissions.
            // For now, since we only seeded basic roles, we build the list based on the RoleName.
            NavItems.Clear();

            if (_role == "Admin")
            {
                NavItems.Add(new NavItem { Title = "Overview", Icon = "ViewDashboard", PageType = "AdminDashboard_Overview" });
                NavItems.Add(new NavItem { Title = "Students", Icon = "AccountGroup", PageType = "AdminDashboard_Students" }); 
                NavItems.Add(new NavItem { Title = "Teachers", Icon = "HumanMaleBoard", PageType = "AdminDashboard_Teachers" });
                NavItems.Add(new NavItem { Title = "Academic Year", Icon = "CalendarRange", PageType = "Modal_AcademicYear" });
                NavItems.Add(new NavItem { Title = "Attendance", Icon = "CheckCircleOutline", PageType = "Modal_Attendance" });
            }
            else if (_role == "Teacher")
            {
                NavItems.Add(new NavItem { Title = "Home", Icon = "Home", PageType = "TeacherDashboard_Home" });
                NavItems.Add(new NavItem { Title = "Attendance", Icon = "CalendarCheck", PageType = "TeacherDashboard_Attendance" });
                NavItems.Add(new NavItem { Title = "Results", Icon = "FormatListChecks", PageType = "TeacherDashboard_Results" });
                NavItems.Add(new NavItem { Title = "Lesson Plan", Icon = "BookOpenPageVariant", PageType = "TeacherDashboard_LessonPlan" });
                NavItems.Add(new NavItem { Title = "Promotion", Icon = "ArrowUpBoldHexagonOutline", PageType = "TeacherDashboard_Promotion" });
                NavItems.Add(new NavItem { Title = "Fee Status", Icon = "CashMultiple", PageType = "TeacherDashboard_FeeStatus" });
                NavItems.Add(new NavItem { Title = "My Salary", Icon = "BankTransfer", PageType = "TeacherDashboard_Salary" });
                NavItems.Add(new NavItem { Title = "Notices", Icon = "BulletinBoard", PageType = "TeacherDashboard_Notices" });
            }
            else if (_role == "Student")
            {
                NavItems.Add(new NavItem { Title = "Home", Icon = "Home", PageType = "StudentDashboard_Home" });
                NavItems.Add(new NavItem { Title = "My Results", Icon = "FormatListChecks", PageType = "StudentDashboard_Results" });
                NavItems.Add(new NavItem { Title = "My Attendance", Icon = "CalendarCheck", PageType = "StudentDashboard_Attendance" });
                NavItems.Add(new NavItem { Title = "My Fee Status", Icon = "CashMultiple", PageType = "StudentDashboard_Fee" });
                NavItems.Add(new NavItem { Title = "Lesson Plan", Icon = "BookOpenPageVariant", PageType = "StudentDashboard_LessonPlan" });
                NavItems.Add(new NavItem { Title = "Notices", Icon = "BulletinBoard", PageType = "StudentDashboard_Notices" });
            }
        }

        private void OnNavigate(object? pageTypeObj)
        {
            string pageType = pageTypeObj as string ?? string.Empty;
            switch (pageType)
            {
                case "AdminDashboard_Overview":
                    MainFrame.Navigate(new AdminDashboard("Overview"));
                    break;
                case "AdminDashboard_Students":
                    MainFrame.Navigate(new AdminDashboard("Students"));
                    break;
                case "AdminDashboard_Teachers":
                    MainFrame.Navigate(new AdminDashboard("Teachers"));
                    break;
                case "Modal_AcademicYear":
                    new AcademicYear().ShowDialog();
                    break;
                case "Modal_Attendance":
                    new AttendanceMarking().ShowDialog();
                    break;
                case "TeacherDashboard_Home":
                    MainFrame.Navigate(new TeacherDashboard(_referenceId, "Home"));
                    break;
                case "TeacherDashboard_Attendance":
                    MainFrame.Navigate(new TeacherDashboard(_referenceId, "Attendance"));
                    break;
                case "TeacherDashboard_Results":
                    MainFrame.Navigate(new TeacherDashboard(_referenceId, "Results"));
                    break;
                case "TeacherDashboard_LessonPlan":
                    MainFrame.Navigate(new TeacherDashboard(_referenceId, "LessonPlan"));
                    break;
                case "TeacherDashboard_Promotion":
                    MainFrame.Navigate(new TeacherDashboard(_referenceId, "Promotion"));
                    break;
                case "TeacherDashboard_FeeStatus":
                    MainFrame.Navigate(new TeacherDashboard(_referenceId, "FeeStatus"));
                    break;
                case "TeacherDashboard_Salary":
                    MainFrame.Navigate(new TeacherDashboard(_referenceId, "Salary"));
                    break;
                case "TeacherDashboard_Notices":
                    MainFrame.Navigate(new TeacherDashboard(_referenceId, "Notices"));
                    break;
                case "StudentDashboard_Home":
                    MainFrame.Navigate(new StudentDashboard(_referenceId, "Home"));
                    break;
                case "StudentDashboard_Results":
                    MainFrame.Navigate(new StudentDashboard(_referenceId, "Results"));
                    break;
                case "StudentDashboard_Attendance":
                    MainFrame.Navigate(new StudentDashboard(_referenceId, "Attendance"));
                    break;
                case "StudentDashboard_Fee":
                    MainFrame.Navigate(new StudentDashboard(_referenceId, "Fee"));
                    break;
                case "StudentDashboard_LessonPlan":
                    MainFrame.Navigate(new StudentDashboard(_referenceId, "LessonPlan"));
                    break;
                case "StudentDashboard_Notices":
                    MainFrame.Navigate(new StudentDashboard(_referenceId, "Notices"));
                    break;
            }
        }

        private void OnLogout(object? parameter)
        {
            var landing = new LandingPage();
            landing.Show();
            this.Close();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
