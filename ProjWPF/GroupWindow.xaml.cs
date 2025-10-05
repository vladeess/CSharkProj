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
    public partial class GroupWindow : Window
    {
        // Типы сортировки.
        public enum SortBy
        {
            Asc, Desc
        }

        private readonly GroupService groupService;
        private readonly GroupViewModel model;
        private SortBy sortBy = SortBy.Asc;
        private List<GroupDTO>? all = null;
        public GroupWindow()
        {
            InitializeComponent();

            // Объявили mapper и промежуточно задали конфигурацию.
            var mapper = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new GroupProfile());
            }).CreateMapper();

            groupService = new GroupService(mapper);
            model = new GroupViewModel();
            DataContext = model;

            // Начальный список.
            BeginList();
        }
        private void Sort()
        {
            switch (sortBy)
            {
                case SortBy.Desc:
                    all?.Sort((a, b) => a.Name.CompareTo(b.Name));
                    all?.Reverse();
                    break;
                default:
                    all?.Sort((a, b) => a.Name.CompareTo(b.Name));
                    break;
            }
            model.Items.Clear();
            all?.ForEach(model.Items.Add);
        }
        private void BeginList()
        {
            all = groupService.GetAll();
            Sort();
        }

        // Добавление.
        private void MenuAddClick(object sender, RoutedEventArgs e)
        {
            var form = new GroupAddWindow(); // Без параметров - добавление.
            if (form.ShowDialog() == true)
            {
                var newGroup = form.Group;
                groupService.Add(newGroup);
                model.Items.Add(newGroup);
            }
        }

        // Удаление.
        private void MenuDeleteClick(object sender, RoutedEventArgs e)
        {
            if (model.SelectedGroup == null)
            {
                MessageBox.Show("Не выделено");
                return;
            }
            if (MessageBox.Show("Удалить?", Constants.HEADER_EDIT,
                MessageBoxButton.YesNo, MessageBoxImage.Question,
                MessageBoxResult.No) == MessageBoxResult.Yes)
            {
                groupService.DeleteByKey(model.SelectedGroup.Name);
                all?.Remove(model.SelectedGroup);
                model.Items.Remove(model.SelectedGroup);
            }
        }

        // Изменение.
        private void MenuEditClick(object sender, RoutedEventArgs e)
        {
            if (model.SelectedGroup == null)
            {
                MessageBox.Show("Не выделено");
                return;
            }
            var sel = model.SelectedGroup;
            var oldName = sel.Name;
            var form = new GroupAddWindow(sel);
            if (form.ShowDialog() == true)
            {
                groupService.Update(form.Group);
                if (!oldName.Equals(form.Group.Name))
                {
                    groupService.DeleteByKey(oldName);
                }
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
                    item.Name.Contains(strFind))
                .ToList();
            Sort();
        }

        // Исходный.
        private void ButtonClearClick(object sender, RoutedEventArgs e)
        {
            BeginList();
        }
        // Установка методов сортировки.
      
        public void SortByName(object sender, MouseEventArgs e)
        {
            sortBy = sortBy == SortBy.Asc ? SortBy.Desc : SortBy.Asc;
            Sort();
        }
        // Меню Закрыть.
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

    }
}