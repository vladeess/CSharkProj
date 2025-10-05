using ProjBLL.DTO;
using System.Windows;
using ProjWPF.Classes;
using AutoMapper;
using ProjBLL.Services;
using ProjBLL.Interfaces;
using ProjBLL.Profiles;

namespace ProjWPF
{
    /// <summary>
    /// Логика взаимодействия для UserAddWindow.xaml
    /// </summary>
    public partial class UserAddWindow : Window
    {
        private enum Mode { Add, Edit }
        private Mode mode = Mode.Add;

        private UserDTO user;
        public UserDTO User { get => user; }
        private GroupService? groupService = null;
        private UserService? userService = null;

        // Конструктор режима добавления.
        public UserAddWindow()
        {
            InitializeComponent();
            mode = Mode.Add;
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
            userService = new UserService(mapper);
            groupComboBox.ItemsSource = groupService.GetAll().Select(x => x.Name).ToList();
            user = new UserDTO(); // Пустой.
            butttonApply.Content = "Добавить";
            Title = "Добавить пользователя";
        }
        
        // Конструктор режима изменения.
        public UserAddWindow(UserDTO user)
        {
            InitializeComponent();
            mode = Mode.Edit;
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
            userService = new UserService(mapper);
            groupComboBox.ItemsSource = groupService.GetAll().Select(x => x.Name).ToList();
            this.user = user;
            butttonApply.Content = "Изменить";
            Title = "Изменить пользователя";
            editLogin.Text = user.Login.Trim();
            editPassword.Text = string.Empty;
            editRole.Text = user.Role.Trim();
            groupComboBox.SelectedValue = user.Group.Trim();
            editName.Text = user.Name.Trim();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var Login = editLogin.Text.Trim();
            var Password = editPassword.Text.Trim();
            var Role = editRole.Text.Trim();
            var Group = groupComboBox.Items.Count > 0 && groupComboBox.SelectedIndex >=0 ? groupComboBox.SelectedValue.ToString() : null;
            var Name = editName.Text.Trim();

            // Проверка корректности ввода.
            if (Login.Length < 1)
            {
                MessageBox.Show(string.Format(Constants.ERR_FIELD_EMPTY, "Логин"), Constants.HEADER_EDIT, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (Password.Length < 1)
            {
                MessageBox.Show(string.Format(Constants.ERR_FIELD_EMPTY, "Пароль"), Constants.HEADER_EDIT, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (Role.Length < 1)
            {
                MessageBox.Show(string.Format(Constants.ERR_FIELD_EMPTY, "Роль"), Constants.HEADER_EDIT, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (Group == null)
            {
                MessageBox.Show("Группа не задана.", Constants.HEADER_EDIT, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (Group.Length < 1)
            {
                MessageBox.Show(string.Format(Constants.ERR_FIELD_EMPTY, "Группа"), Constants.HEADER_EDIT, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (Name.Length < 1)
            {
                MessageBox.Show(string.Format(Constants.ERR_FIELD_EMPTY, "Имя"), Constants.HEADER_EDIT, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var sameLogin = Login.Equals(user.Login);
            if (mode == Mode.Add || (mode == Mode.Edit && !sameLogin))
            {
                var users = userService.GetAll();
                var loginExists = users.Where(user => user.Login.Equals(Login)).Count() > 0;
                if (loginExists)
                {
                    MessageBox.Show(Constants.ERR_LOGIN_BUSY, Constants.HEADER_EDIT, MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            // создаем соль
            var salt = LoginWindow.GenerateSalt();

            // создаем Sha256-хеш
            var sha256Hash = LoginWindow.GenerateSha256Hash(Password, salt);

            user.Login = Login;
            user.Password = sha256Hash;
            user.Salt = salt;
            user.Role = Role;
            user.Group = Group;
            user.Name = Name;
            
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
