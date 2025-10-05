using AutoMapper;
using ProjBLL.Interfaces;
using ProjBLL.Profiles;
using ProjBLL.Services;
using ProjWPF.Classes;
using System.Windows;

namespace ProjWPF
{
    public partial class MainStudentWindow : Window
    {
        private readonly ScheduleService scheduleService;
        private readonly UserService userService;

        public MainStudentWindow()
        {
            InitializeComponent();
            // Объявили mapper и промежуточно задали конфигурацию.
            var mapper = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new ScheduleProfile());
                cfg.AddProfile(new GroupProfile());
                cfg.AddProfile(new SubjectProfile());
                cfg.AddProfile(new ClassroomProfile());
                cfg.AddProfile(new ClsProfile());
                cfg.AddProfile(new SubjectClsProfile());
                cfg.AddProfile(new UserProfile());
            }).CreateMapper();

            scheduleService = new ScheduleService(mapper);
            userService = new UserService(mapper);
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
        private void MyClasses_Click(object sender, RoutedEventArgs e)
        {
            // Проверка сущестования расписания для группы студента.
            var mySchedule = scheduleService.FindByKey(LoginWindow.USER.Group);
            if (mySchedule != null)
            {
                var f = new SubjectClsWindow(mySchedule);
                f.ShowDialog();
            }
            else
            {
                MessageBox.Show(string.Format(Constants.ERR_NOT_SCHEDULE,
                    LoginWindow.USER.Group), Constants.HEADER_EDIT,
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Profile_Click(object sender, RoutedEventArgs e)
        {
            var oldLogin = LoginWindow.USER.Login;
            var form = new ProfileWindow(LoginWindow.USER);
            if (form.ShowDialog() == true)
            {
                userService.Update(form.User);
                if (!oldLogin.Equals(form.User.Login)) {
                    userService.DeleteByKey(oldLogin);
                }
            }
        }
    }
}