using AutoMapper;
using ProjWPF.Classes;
using ProjBLL.DTO;
using ProjBLL.Profiles;
using ProjBLL.Services;
using System.Windows;
using ProjBLL.Interfaces;
using ProjDAL.Entities;

namespace ProjWPF
{
    /// <summary>
    /// Логика взаимодействия для ScheduleAddWindow.xaml
    /// </summary>
    public partial class ClassAddWindow : Window
    {
        private enum Mode { Add, Edit }
        private Mode mode;
        private ClsDTO? cls;

        private ClassroomService classroomService = null;
        private ScheduleService scheduleService = null;
        private GroupService groupService = null;
        private SubjectService subjectService = null;

        public ClsDTO? Cls { get => cls; }

        ScheduleDTO scheduleDTO;
        SubjectClsDTO subjectClsDTO;

        // Конструктор режима добавления.
        public ClassAddWindow(ScheduleDTO scheduleDTO, SubjectClsDTO subjectClsDTO)
        {
            InitializeComponent();
            mode = Mode.Add;
            this.scheduleDTO = scheduleDTO;
            this.subjectClsDTO = subjectClsDTO;
            cls = new()
            {
                Type = "",
                Day = "",
                Time = "",
                Classroom = ""
            };
            butttonApply.Content = "Добавить";
            Title = "Добавить занятие";
            SetComboBoxes();
        }
        private void SetComboBoxes()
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
            }).CreateMapper();

            scheduleService = new ScheduleService(mapper);
            groupService = new GroupService(mapper);
            subjectService = new SubjectService(mapper);
            classroomService = new ClassroomService(mapper);
            
            classroomComboBox.ItemsSource = classroomService.GetAll().Select(x => x.Name).ToList();
        }
        // Конструктор режима изменения.
        public ClassAddWindow(ClsDTO? cls, ScheduleDTO scheduleDTO, SubjectClsDTO subjectClsDTO)
        {
            InitializeComponent();
            mode = Mode.Edit;
            this.cls = cls;
            this.scheduleDTO = scheduleDTO;
            this.subjectClsDTO = subjectClsDTO;
            butttonApply.Content = "Изменить";
            Title = "Изменить занятия";
            SetComboBoxes();
            editType.Text = cls?.Type;
            editDay.Text = cls?.Day;
            editTime.Text = cls?.Time;
            classroomComboBox.SelectedValue = cls?.Classroom;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var ownerType = editType.SelectedIndex < 0 ? string.Empty : editType.Text;
            var Day = editDay.SelectedIndex < 0 ? string.Empty : editDay.Text;
            var Time = editTime.SelectedIndex < 0 ? string.Empty : editTime.Text;
            var Classroom = classroomComboBox.SelectedIndex < 0 ? string.Empty : classroomComboBox.SelectedValue.ToString();

            // Проверка корректности ввода.
            if (ownerType == null || ownerType.Length < 1)
            {
                MessageBox.Show(string.Format(Constants.ERR_FIELD_EMPTY, "Тип"), Constants.HEADER_EDIT, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (Day == null || Day.Length < 1)
            {
                MessageBox.Show(string.Format(Constants.ERR_FIELD_EMPTY, "День"), Constants.HEADER_EDIT, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (Time == null || Time.Length < 1)
            {
                MessageBox.Show(string.Format(Constants.ERR_FIELD_EMPTY, "Время"), Constants.HEADER_EDIT, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (Classroom == null || Classroom.Length < 1)
            {
                MessageBox.Show(string.Format(Constants.ERR_FIELD_EMPTY, "Аудитория"), Constants.HEADER_EDIT, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }


            // У нас только добавление!!!!!!!!!!!!!!!!!!!
            var scheduleTables = scheduleService.GetTable();
            // Ищем теже время и аудиторию.
            var classes = scheduleTables.FindAll(scheduleRow =>
                scheduleRow.Day.Equals(Day) &&
                scheduleRow.Time.Equals(Time) &&
                scheduleRow.Classroom.Equals(Classroom));
            // Если аудитория занята на это время. То есть есть занятия.
            if (classes.Count > 0)
            {
                // Достаточно взять первое занятие.
                // Если их будет много, то они все на одной и той же лекции.
                var lection = classes.First();
                // Если тот же предмет и лекция.
                var IsSameLection = lection.Subject == subjectClsDTO.Subject && lection.Type == "Лекция";
                // Если предмет другой или не лекция, то добавить нельзя.
                if (!IsSameLection || ownerType != "Лекция")
                {
                    MessageBox.Show("В одно время на одном предмете не может быть несколько групп, если это не лекция!", Constants.HEADER_EDIT, MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                // Если уже для группы есть такое занятие.
                var IsGroupExists = classes.Select(scheduleRow => scheduleRow.Group).Contains(scheduleDTO.Group);
                if (IsGroupExists)
                {
                    MessageBox.Show("Такое занятие уже есть!", Constants.HEADER_EDIT, MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            cls.Type = ownerType;
            cls.Day = Day;
            cls.Time = Time;
            cls.Classroom = Classroom;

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