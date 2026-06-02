using System.Windows;

namespace School_Automation
{
    public partial class LandingPage : Window
    {
        public LandingPage()
        {
            InitializeComponent();
        }

        private void btnStudent_Click(object sender, RoutedEventArgs e)
        {
            StudentLogin studentForm = new StudentLogin();
            studentForm.Show();
        }

        private void btnTeacher_Click(object sender, RoutedEventArgs e)
        {
            TeacherLogin teacherForm = new TeacherLogin();
            teacherForm.Show();
        }

        private void btnAdmin_Click(object sender, RoutedEventArgs e)
        {
            AdminLogin adminLogin = new AdminLogin();
            adminLogin.Show();
        }

        private void btnChangePassword_Click(object sender, RoutedEventArgs e)
        {
            ChangePassword changePassword = new ChangePassword();
            changePassword.Show();
            this.Close();
        }
    }
}
