using System.Windows;
using System.Windows.Input;
using AutoMapper;
using ProjBLL.DTO;
using ProjBLL.Profiles;
using ProjBLL.Services;
using ProjWPF.ViewModels;
using ProjWPF.Classes;

namespace ProjWPF
{
    public partial class ClassWindow : Window
    {
        // Типы сортировки.
        public enum SortBy
        {
            Type, Day, Time, Classroom
        }

        private readonly ScheduleService scheduleService;
        private readonly GroupService groupService;
        private readonly SubjectService subjectService;
        private readonly ClassroomService classroomService;
        private readonly ClassViewModel model;
        private SortBy sortBy = SortBy.Type;

        private ScheduleDTO? scheduleDTO;

        private List<ClsDTO>? all = null;
        private SubjectClsDTO subjectClsDTO;
        public ClassWindow(ScheduleDTO? scheduleDTO, SubjectClsDTO subjectClsDTO)
        {
            InitializeComponent();
            this.scheduleDTO = scheduleDTO;

            // Разделяем функционал пользователя.
            menuEdit.Visibility = LoginWindow.USER.Role.Equals(Constants.ROLE_ADMIN) ? Visibility.Visible : Visibility.Collapsed;


            this.subjectClsDTO = subjectClsDTO;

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
            model = new ClassViewModel();
            DataContext = model;

            Title = "Занятия группы " + scheduleDTO.Group + " по предмету " + subjectClsDTO.Subject;
            // Начальный список.
            BeginList();
        }
        private void Sort()
        {
            switch (sortBy)
            {
                case SortBy.Day:
                    all?.Sort((a, b) => a.Day.CompareTo(b.Day));
                    break;
                case SortBy.Time:
                    all?.Sort((a, b) => a.Time.CompareTo(b.Time));
                    break;
                case SortBy.Classroom:
                    all?.Sort((a, b) => a.Classroom.CompareTo(b.Classroom));
                    break;
                default: 
                    all?.Sort((a, b) => a.Type.CompareTo(b.Type));
                    break;
            }
            model.Items.Clear();
            all?.ForEach(model.Items.Add);
        }
        private void BeginList()
        {
            all = subjectClsDTO.Classes?.ToList();
            Sort();
        }

        // Добавление.
        private void MenuAddClick(object sender, RoutedEventArgs e)
        {
            var form = new ClassAddWindow(scheduleDTO, subjectClsDTO); // Без параметров - добавление.
            if (form.ShowDialog() == true)
            {
                subjectClsDTO.Classes.Add(form.Cls);
                scheduleService.Update(scheduleDTO);
                model.Items.Add(form.Cls);
            }
        }

        // Удаление.
        private void MenuDeleteClick(object sender, RoutedEventArgs e)
        {
            if (model.SelectedClass == null)
            {
                MessageBox.Show("Не выделено");
                return;
            }
            if (MessageBox.Show("Удалить?", Constants.HEADER_EDIT,
                MessageBoxButton.YesNo, MessageBoxImage.Question,
                MessageBoxResult.No) == MessageBoxResult.Yes)
            {
                subjectClsDTO.Classes.Remove(model.SelectedClass);
                scheduleService.Update(scheduleDTO);
                model.Items.Remove(model.SelectedClass);
            }
        }

        // Изменение.
        private void MenuEditClick(object sender, RoutedEventArgs e)
        {
            if (model.SelectedClass == null)
            {
                MessageBox.Show("Не выделено");
                return;
            }
            var sel = model.SelectedClass;
            var form = new ClassAddWindow(sel, scheduleDTO, subjectClsDTO);
            if (form.ShowDialog() == true)
            {
                scheduleService.Update(scheduleDTO);
                BeginList();
            }
        }

        // Поиск.
        private void ButtonFindClick(object sender, RoutedEventArgs e)
        {
            var strFind = editFind.Text.Trim();
            if (strFind.Length < 1)
            {
                MessageBox.Show(Constants.ERR_FIND_EMPTY,
                    Constants.HEADER_FIND,
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }
            // Выборка.
            all = all?
                .Where(item =>
                    item.Type.Contains(strFind) ||
                    item.Day.Contains(strFind) ||
                    item.Classroom.Contains(strFind) ||
                    item.Time.Contains(strFind))
                .ToList();
            Sort();
        }

        // Исходный.
        private void ButtonClearClick(object sender, RoutedEventArgs e)
        {
            BeginList();
        }
        // Установка методов сортировки.
        public void SortByType(object sender, MouseEventArgs e)
        {
            sortBy = SortBy.Type;
            Sort();
        }
        public void SortByDay(object sender, MouseEventArgs e)
        {
            sortBy = SortBy.Day;
            Sort();
        }
        public void SortByTime(object sender, MouseEventArgs e)
        {
            sortBy = SortBy.Time;
            Sort();
        }
        public void SortByClassroom(object sender, MouseEventArgs e)
        {
            sortBy = SortBy.Classroom;
            Sort();
        }
        // Меню Закрыть.
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}