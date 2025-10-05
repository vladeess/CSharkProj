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
    public partial class SubjectClsWindow : Window
    {
        // Типы сортировки.
        public enum SortBy
        {
            Group, Subject, Hours
        }

        private readonly ScheduleService scheduleService;
        private readonly GroupService groupService;
        private readonly SubjectService subjectService;
        private readonly ClassroomService classroomService;
        private readonly SubjectClsViewModel model;
        private SortBy sortBy = SortBy.Group;
        private List<SubjectClsDTO>? all = null;
        ScheduleDTO scheduleDTO;
        public SubjectClsWindow(ScheduleDTO scheduleDTO)
        {
            InitializeComponent();
            this.scheduleDTO = scheduleDTO;

            // Разделяем функционал пользователя.
            menuEdit.Visibility = LoginWindow.USER.Role.Equals(Constants.ROLE_ADMIN) ? Visibility.Visible : Visibility.Collapsed;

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
            model = new SubjectClsViewModel();
            DataContext = model;

            Title = "Предметы и часты группы " + scheduleDTO.Group;
            // Начальный список.
            BeginList();
        }
        private void Sort()
        {
            switch (sortBy)
            {
                case SortBy.Subject:
                    all?.Sort((a, b) => a.Subject.CompareTo(b.Subject));
                    break;
                case SortBy.Hours:
                    all?.Sort((a, b) => a.Hours.CompareTo(b.Hours));
                    break;
            }
            model.Items.Clear();
            all?.ForEach(model.Items.Add);
        }
        private void BeginList()
        {
            all = scheduleDTO.SubjectClasses;
            Sort();
        }

        // Добавление.
        private void MenuAddClick(object sender, RoutedEventArgs e)
        {
            var form = new SubjectClsAddWindow(scheduleDTO); // Без параметров - добавление.
            if (form.ShowDialog() == true)
            {
                var newSchedule = form.SubjectCls;
                scheduleDTO.SubjectClasses.Add(newSchedule);
                scheduleService.Update(scheduleDTO);
                model.Items.Add(newSchedule);
            }
        }

        // Удаление.
        private void MenuDeleteClick(object sender, RoutedEventArgs e)
        {
            if (model.SelectedSubjectCls == null)
            {
                MessageBox.Show("Не выделено");
                return;
            }
            if (MessageBox.Show("Удалить?", Constants.HEADER_EDIT,
                MessageBoxButton.YesNo, MessageBoxImage.Question,
                MessageBoxResult.No) == MessageBoxResult.Yes)
            {
                scheduleDTO.SubjectClasses.Remove(model.SelectedSubjectCls);
                all?.Remove(model.SelectedSubjectCls);
                model.Items.Remove(model.SelectedSubjectCls);
            }
        }

        // Изменение.
        private void MenuEditClick(object sender, RoutedEventArgs e)
        {
            if (model.SelectedSubjectCls == null)
            {
                MessageBox.Show("Не выделено");
                return;
            }
            var sel = model.SelectedSubjectCls;
            var form = new SubjectClsAddWindow(sel, scheduleDTO);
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
                    item.Subject.Contains(strFind) ||
                    item.Hours.Contains(strFind))
                .ToList();
            Sort();
        }

        // Исходный.
        private void ButtonClearClick(object sender, RoutedEventArgs e)
        {
            BeginList();
        }
        // Установка методов сортировки.
        public void SortByGroup(object sender, MouseEventArgs e)
        {
            sortBy = SortBy.Group;
            Sort();
        }
        public void SortBySubject(object sender, MouseEventArgs e)
        {
            sortBy = SortBy.Subject;
            Sort();
        }
        public void SortByHours(object sender, MouseEventArgs e)
        {
            sortBy = SortBy.Hours;
            Sort();
        }
        // Меню Закрыть.
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void ClassesClick(object sender, RoutedEventArgs e)
        {
            if (model.SelectedSubjectCls == null)
            {
                MessageBox.Show("Не выделено");
                return;
            }
            var f = new ClassWindow(scheduleDTO, model.SelectedSubjectCls);
            f.ShowDialog();
        }
    }
}