using AutoMapper;
using ProjBLL.DTO;
using ProjBLL.Interfaces;
using ProjBLL.Profiles;
using ProjBLL.Services;
using ProjWPF.Classes;
using System.Windows;

namespace ProjWPF
{
    /// <summary>
    /// Логика взаимодействия для GroupAddWindow.xaml
    /// </summary>
    public partial class GroupAddWindow : Window
    {
        private GroupDTO group;
        public GroupDTO Group { get => group; }

        private readonly GroupService groupService;


        // Конструктор режима добавления.
        public GroupAddWindow()
        {
            InitializeComponent();
            group = new GroupDTO(); // Пустой.
            butttonApply.Content = "Добавить";
            Title = "Добавить группу";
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
        }
        
        // Конструктор режима изменения.
        public GroupAddWindow(GroupDTO group)
        {
            InitializeComponent();
            this.group = group;
            butttonApply.Content = "Изменить";
            Title = "Изменить группу";
            editName.Text = group.Name.Trim();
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
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var Name = editName.Text.Trim();

            // Проверка корректности ввода.
            if (Name.Length < 1)
            {
                MessageBox.Show(string.Format(Constants.ERR_FIELD_EMPTY, "Имя"), Constants.HEADER_EDIT, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (groupService.GetAll().FindAll(s => s.Name.Equals(Name)).Count > 0)
            {
                MessageBox.Show(string.Format("Группа {0} уже создана.", Name), Constants.HEADER_EDIT, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }



            group.Name = Name;
            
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