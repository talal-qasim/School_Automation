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
            MainWindow studentForm = new MainWindow();
            studentForm.Show();
        }

        private void btnTeacher_Click(object sender, RoutedEventArgs e)
        {
            TeacherRegistration teacherForm = new TeacherRegistration();
            teacherForm.Show();
        }

        private void btnAdmin_Click(object sender, RoutedEventArgs e)
        {
            AdminLogin adminLogin = new AdminLogin();
            adminLogin.Show();
        }
    }
}