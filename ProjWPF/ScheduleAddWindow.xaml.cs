using AutoMapper;
using ProjBLL.DTO;
using ProjBLL.Profiles;
using ProjBLL.Services;
using System.Windows;
using ProjWPF.Classes;

namespace ProjWPF
{
    /// <summary>
    /// Логика взаимодействия для ScheduleAddWindow.xaml
    /// </summary>
    public partial class ScheduleAddWindow : Window
    {
        private ScheduleDTO schedule;

        private GroupService groupService = null;
        private SubjectService subjectService = null;
        private ScheduleService scheduleService = null;

        public ScheduleDTO Schedule { get => schedule; }

        // Конструктор режима добавления.
        public ScheduleAddWindow()
        {
            InitializeComponent();
            schedule = new ScheduleDTO(); // Пустой.
            butttonApply.Content = "Добавить";
            Title = "Добавить расписание группы";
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

            groupService = new GroupService(mapper);
            subjectService = new SubjectService(mapper);
            scheduleService = new ScheduleService(mapper);

            groupComboBox.ItemsSource = groupService.GetAll().Select(x => x.Name).ToList();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var Group = groupComboBox.Items.Count < 1 || groupComboBox.SelectedIndex < 0 ? null : groupComboBox.SelectedValue.ToString();

            // Проверка корректности ввода.
            if (Group == null)
            {
                MessageBox.Show(string.Format(Constants.ERR_FIELD_EMPTY, "Группа"), Constants.HEADER_EDIT, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            
            // Проверка на существование расписания.
            var schedules = scheduleService.GetAll();
            var scheduleExist = schedules.Where(s => s.Group == Group).Count() > 0;
            if (scheduleExist) {
                MessageBox.Show(string.Format("Для группы {0} расписание уже есть.", Group), Constants.HEADER_EDIT, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            schedule.Group = Group;
            DialogResult = true;
            Close();
        }
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}