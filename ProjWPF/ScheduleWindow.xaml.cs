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
    public partial class ScheduleWindow : Window
    {
        // Типы сортировки.
        public enum SortBy
        {
            Group
        }

        private readonly ScheduleService scheduleService;
        private readonly GroupService groupService;
        private readonly SubjectService subjectService;
        private readonly ClassroomService classroomService;
        private readonly ScheduleViewModel model;
        private SortBy sortBy = SortBy.Group;
        private List<ScheduleDTO>? all = null;
        public ScheduleWindow()
        {
            InitializeComponent();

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
            model = new ScheduleViewModel();
            DataContext = model;

            // Начальный список.
            BeginList();
        }
        private void Sort()
        {
            switch (sortBy)
            {
                case SortBy.Group: 
                    all?.Sort((a, b) => a.Group.CompareTo(b.Group));
                    break;
            }
            model.Items.Clear();
            all?.ForEach(model.Items.Add);
        }
        private void BeginList()
        {
            all = scheduleService.GetAll();
            Sort();
        }

        // Добавление.
        private void MenuAddClick(object sender, RoutedEventArgs e)
        {
            var form = new ScheduleAddWindow(); // Без параметров - добавление.
            if (form.ShowDialog() == true)
            {
                var newSchedule = form.Schedule;
                scheduleService.Add(newSchedule);
                model.Items.Add(newSchedule);
            }
        }

        // Удаление.
        private void MenuDeleteClick(object sender, RoutedEventArgs e)
        {
            if (model.SelectedSchedule == null)
            {
                MessageBox.Show("Не выделено");
                return;
            }
            if (MessageBox.Show("Удалить?", Constants.HEADER_EDIT,
                MessageBoxButton.YesNo, MessageBoxImage.Question,
                MessageBoxResult.No) == MessageBoxResult.Yes)
            {
                scheduleService.DeleteByKey(model.SelectedSchedule.Group);
                all?.Remove(model.SelectedSchedule);
                model.Items.Remove(model.SelectedSchedule);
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
                    item.Group.Contains(strFind))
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
       
        // Меню Закрыть.
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void ClassesClick(object sender, RoutedEventArgs e)
        {
            if (model.SelectedSchedule == null)
            {
                MessageBox.Show("Не выделено");
                return;
            }
            var f = new SubjectClsWindow(model.SelectedSchedule);
            f.ShowDialog();
        }
    }
}