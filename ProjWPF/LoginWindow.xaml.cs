using AutoMapper;
using ProjBLL.DTO;
using ProjBLL.Profiles;
using ProjBLL.Services;
using ProjWPF.Classes;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace ProjWPF
{
    /// <summary>
    /// Логика взаимодействия для UserAddWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        // Авторизироованный пользователь.
        public static UserDTO? USER = null;

        private readonly UserService userService;

        public LoginWindow()
        {
            InitializeComponent();
            // Объявили mapper и промежуточно задали конфигурацию.
            var mapper = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new UserProfile());
            }).CreateMapper();

            userService = new UserService(mapper);
        }
        // Создается случайная строка - соль.
        public static string GenerateSalt()
        {
            var rng = RandomNumberGenerator.Create();
            var buffer = new byte[64];
            rng.GetBytes(buffer);
            return Convert.ToBase64String(buffer);
        }

        // Создания хешированного SHA256 пароля.
        public static string GenerateSha256Hash(string password, string salt)
        {
            var bytes = Encoding.UTF8.GetBytes(password + salt);
            var hash = SHA256.HashData(bytes);
            return ByteArrayToHexString(hash);
        }
        private static string ByteArrayToHexString(byte[] bytes)
        {
            StringBuilder sb = new(bytes.Length * 2);
            foreach (byte b in bytes)
            {
                sb.AppendFormat("{0:x2}", b);
            }
            return sb.ToString();
        }
        private void ButtonLoginClick(object sender, RoutedEventArgs e)
        {
            var Login = editLogin.Text.Trim();
            var Password = editPassword.Password.Trim();
            editLogin.Clear();
            editPassword.Clear();
            USER = userService.FindByKey(Login);
            if (USER != null)
            {
                var sha256Hash = GenerateSha256Hash(Password, USER.Salt);
                // Пароль неверный.
                if (!USER.Password.Equals(sha256Hash))
                {
                    USER = null;
                }
            }
            if (USER != null)
            {
                Hide();
                switch (USER.Role)
                {
                    case Constants.ROLE_ADMIN:
                        var formAdmin = new MainAdminWindow();
                        formAdmin.ShowDialog();
                        break;

                    case Constants.ROLE_STUDENT:
                        var formStudent = new MainStudentWindow();
                        formStudent.ShowDialog();
                        break;

                    // Неизвестное право пользователя. Ошибка БД.
                    default:
                        MessageBox.Show(Constants.ERR_BD_01, Constants.HEADER_LOGIN,
                                MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                }
                Show();
            }
            else
            {
                MessageBox.Show("Ошибка логина и(или) пароля.", Constants.HEADER_LOGIN,
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ButtonCloseClick(object sender, RoutedEventArgs e)
        {
            Close();
        }
        // Нажатие Enter в поле редактирования.
        private void KeyDownClick(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ButtonLoginClick(sender, new RoutedEventArgs());
            }
        }
    }
}
