using System.Windows;

namespace ProjWPF
{
    public partial class MainAdminWindow : Window
    {
        public MainAdminWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var f = new UserWindow();
            f.ShowDialog();

        }

        private void User_Click(object sender, RoutedEventArgs e)
        {
            var f = new UserWindow();
            f.ShowDialog();
        }
        private void Group_Click(object sender, RoutedEventArgs e)
        {
            var f = new GroupWindow();
            f.ShowDialog();
        }
        private void Schedule_Click(object sender, RoutedEventArgs e)
        {
            var f = new ScheduleWindow();
            f.ShowDialog();
        }
        private void Subject_Click(object sender, RoutedEventArgs e)
        {
            var f = new SubjectWindow();
            f.ShowDialog();
        }
        private void Classroom_Click(object sender, RoutedEventArgs e)
        {
            var f = new ClassroomWindow();
            f.ShowDialog();
        }
        // Меню Закрыть.
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
        private void ScheduleTable_Click(object sender, RoutedEventArgs e)
        {
            var f = new ScheduleTableWindow();
            f.ShowDialog();
        }
    }
}