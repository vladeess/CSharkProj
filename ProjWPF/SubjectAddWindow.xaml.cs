using ProjBLL.DTO;
using System.Windows;
using ProjWPF.Classes;
using ProjBLL.Services;
using AutoMapper;
using ProjBLL.Interfaces;
using ProjBLL.Profiles;

namespace ProjWPF
{
    /// <summary>
    /// Логика взаимодействия для SubjectAddWindow.xaml
    /// </summary>
    public partial class SubjectAddWindow : Window
    {
        private SubjectDTO subject;
        public SubjectDTO Subject { get => subject; }
        SubjectService subjectService;


        // Конструктор режима добавления.
        public SubjectAddWindow()
        {
            InitializeComponent();
            subject = new SubjectDTO(); // Пустой.
            butttonApply.Content = "Добавить";
            Title = "Добавить предмет";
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

            subjectService = new SubjectService(mapper);

        }

        // Конструктор режима изменения.
        public SubjectAddWindow(SubjectDTO subject)
        {
            InitializeComponent();
            this.subject = subject;
            butttonApply.Content = "Изменить";
            Title = "Изменить предмет";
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

            subjectService = new SubjectService(mapper);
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


            if (subjectService.GetAll().FindAll(s => s.Name.Equals(Name)).Count > 0)
            {
                MessageBox.Show(string.Format("Предмет {0} уже записан.", Name), Constants.HEADER_EDIT, MessageBoxButton.OK, MessageBoxImage.Error);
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