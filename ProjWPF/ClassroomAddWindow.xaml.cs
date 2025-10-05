using ProjWPF.Classes;
using ProjBLL.DTO;
using System.Windows;
using AutoMapper;
using ProjBLL.Services;
using ProjBLL.Profiles;
using ProjBLL.Interfaces;

namespace ProjWPF
{
    /// <summary>
    /// Логика взаимодействия для ClassroomAddWindow.xaml
    /// </summary>
    public partial class ClassroomAddWindow : Window
    {
        private ClassroomDTO subject;
        public ClassroomDTO Classroom { get => subject; }
        ClassroomService classroomService;
        // Конструктор режима добавления.
        public ClassroomAddWindow()
        {
            InitializeComponent();
            subject = new ClassroomDTO(); // Пустой.
            butttonApply.Content = "Добавить";
            Title = "Добавить аудиторию";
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

            classroomService = new ClassroomService(mapper);


        }

        // Конструктор режима изменения.
        public ClassroomAddWindow(ClassroomDTO subject)
        {
            InitializeComponent();
            this.subject = subject;
            butttonApply.Content = "Изменить";
            Title = "Изменить аудиторию";
            editName.Text = subject.Name.Trim();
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

            classroomService = new ClassroomService(mapper);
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

            if (classroomService.GetAll().FindAll(s => s.Name.Equals(Name)).Count > 0)
            {
                MessageBox.Show(string.Format("Аудитория {0} уже записана.", Name), Constants.HEADER_EDIT, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            subject.Name = Name;
            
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