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
    public partial class UserWindow : Window
    {
        // Типы сортировки.
        public enum SortBy
        {
            Login, Role, Group, Name
        }

        private readonly UserService userService;
        private readonly UserViewModel model;
        private SortBy sortBy = SortBy.Login;
        private List<UserDTO>? all = null;
        public UserWindow()
        {
            InitializeComponent();

            // Объявили mapper и промежуточно задали конфигурацию.
            var mapper = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new UserProfile());
            }).CreateMapper();

            userService = new UserService(mapper);
            model = new UserViewModel();
            DataContext = model;

            // Начальный список.
            BeginList();
        }
        private void Sort()
        {
            switch (sortBy)
            {
                case SortBy.Role:
                    all?.Sort((a, b) => a.Role.CompareTo(b.Role));
                    break;
                case SortBy.Group:
                    all?.Sort((a, b) => a.Group.CompareTo(b.Group));
                    break;
                case SortBy.Name:
                    all?.Sort((a, b) => a.Name.CompareTo(b.Name));
                    break;
                default: 
                    all?.Sort((a, b) => a.Login.CompareTo(b.Login));
                    break;
            }
            model.Items.Clear();
            all?.ForEach(model.Items.Add);
        }
        private void BeginList()
        {
            all = userService.GetAll();
            Sort();
        }

        // Добавление.
        private void MenuAddClick(object sender, RoutedEventArgs e)
        {
            var form = new UserAddWindow(); // Без параметров - добавление.
            if (form.ShowDialog() == true)
            {
                var newUser = form.User;
                userService.Add(newUser);
                model.Items.Add(newUser);
            }
        }

        // Удаление.
        private void MenuDeleteClick(object sender, RoutedEventArgs e)
        {
            if (model.SelectedUser == null)
            {
                MessageBox.Show("Не выделено");
                return;
            }
            if (MessageBox.Show("Удалить?", Constants.HEADER_EDIT,
                MessageBoxButton.YesNo, MessageBoxImage.Question,
                MessageBoxResult.No) == MessageBoxResult.Yes)
            {
                userService.DeleteByKey(model.SelectedUser.Login);
                all?.Remove(model.SelectedUser);
                model.Items.Remove(model.SelectedUser);
            }
        }

        // Изменение.
        private void MenuEditClick(object sender, RoutedEventArgs e)
        {
            if (model.SelectedUser == null)
            {
                MessageBox.Show("Не выделено");
                return;
            }
            var sel = model.SelectedUser;
            var oldLogin = sel.Login;
            var form = new UserAddWindow(sel);
            if (form.ShowDialog() == true)
            {
                userService.Update(form.User);
                if (!oldLogin.Equals(form.User.Login))
                {
                    userService.DeleteByKey(oldLogin);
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
                    item.Login.Contains(strFind) ||
                    item.Role.Contains(strFind) ||
                    item.Group.Contains(strFind) ||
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
        public void SortByLogin(object sender, MouseEventArgs e)
        {
            sortBy = SortBy.Login;
            Sort();
        }
        public void SortByRole(object sender, MouseEventArgs e)
        {
            sortBy = SortBy.Role;
            Sort();
        }
        public void SortByGroup(object sender, MouseEventArgs e)
        {
            sortBy = SortBy.Group;
            Sort();
        }
        public void SortByName(object sender, MouseEventArgs e)
        {
            sortBy = SortBy.Name;
            Sort();
        }
        // Меню Закрыть.
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

    }
}