using AutoMapper;
using ProjBLL.DTO;
using ProjBLL.Profiles;
using ProjBLL.Services;
using System.Windows;
using ProjWPF.Classes;
using ProjBLL.Interfaces;

namespace ProjWPF
{
    /// <summary>
    /// Логика взаимодействия для ScheduleAddWindow.xaml
    /// </summary>
    public partial class SubjectClsAddWindow : Window
    {
        private enum Mode { Add, Edit }
        private Mode mode = Mode.Add;
        private SubjectClsDTO subjectCls;

        private GroupService groupService = null;
        private SubjectService subjectService = null;
        private ScheduleService scheduleService = null;
        ScheduleDTO scheduleDTO;

        public SubjectClsDTO SubjectCls { get => subjectCls; }

        // Конструктор режима добавления.
        public SubjectClsAddWindow(ScheduleDTO scheduleDTO)
        {
            InitializeComponent();
            this.scheduleDTO = scheduleDTO;
            mode = Mode.Add;
            subjectCls = new SubjectClsDTO(); // Пустой.
            butttonApply.Content = "Добавить";
            Title = "Добавить расписание группы";
            setComboBoxes();
        }
        private void setComboBoxes()
        {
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

            subjectService = new SubjectService(mapper);
            scheduleService = new ScheduleService(mapper);
            subjectComboBox.ItemsSource = subjectService.GetAll().Select(x => x.Name).ToList();
        }
        // Конструктор режима изменения.
        public SubjectClsAddWindow(SubjectClsDTO subjectClsDTO, ScheduleDTO scheduleDTO)
        {
            InitializeComponent();
            this.scheduleDTO = scheduleDTO;
            mode = Mode.Edit;
            this.subjectCls = subjectClsDTO;
            butttonApply.Content = "Изменить";
            Title = "Изменить предметы группы";
            editHours.Text = subjectClsDTO.Hours.Trim();
            setComboBoxes();
            subjectComboBox.SelectedValue = subjectClsDTO.Subject;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var Subject = subjectComboBox.Items.Count < 1 || subjectComboBox.SelectedIndex < 0 ? null : subjectComboBox.SelectedValue.ToString();
            var Hours = editHours.Text.Trim();

            // Проверка корректности ввода.
            if (Subject == null)
            {
                MessageBox.Show(string.Format(Constants.ERR_FIELD_EMPTY, "Предмет"), Constants.HEADER_EDIT, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (Hours.Length < 1)
            {
                MessageBox.Show(string.Format(Constants.ERR_FIELD_EMPTY, "Часов"), Constants.HEADER_EDIT, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!int.TryParse(Hours, out int hoursValue))
            {
                MessageBox.Show(string.Format(Constants.ERR_NUMBER_EMPTY, "Часов"), Constants.HEADER_EDIT, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (hoursValue < 1)
            {
                MessageBox.Show(Constants.ERR_HOURS, Constants.HEADER_EDIT, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            // Проверка существования записи по предмету.
            var sameSubject = subjectCls.Subject.Equals(Subject);
            if (mode == Mode.Add || !sameSubject)
            {
                var schedules = scheduleService.GetAll();
                var scheduleExist = schedules
                    .Where(s => s.Group.Equals(scheduleDTO.Group)) // Та же группа.
                    .Where(s => s.SubjectClasses.Where(c => c.Subject == Subject).Count() > 0) // Тот же предмет.
                    .Count() > 0;
                if (scheduleExist)
                {
                    MessageBox.Show(string.Format(Constants.ERR_DOUBLE_SUBJECT, scheduleDTO.Group, Subject), Constants.HEADER_EDIT, MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            subjectCls.Subject = Subject;
            subjectCls.Hours = Hours;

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