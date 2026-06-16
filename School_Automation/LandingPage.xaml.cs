using System.Windows;

using System.Windows.Controls;

namespace School_Automation
{
    public partial class LandingPage : Page
    {
        public LandingPage()
        {
            InitializeComponent();
        }

        private void btnStudent_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new StudentLogin());
        }

        private void btnTeacher_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new TeacherLogin());
        }

        private void btnAdmin_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new AdminLogin());
        }

        private void btnChangePassword_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new ChangePassword());
        }
    }
}
