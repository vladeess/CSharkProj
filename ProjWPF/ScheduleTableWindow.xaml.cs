using System.Windows;
using System.Windows.Input;
using AutoMapper;
using ProjBLL.DTO;
using ProjBLL.Profiles;
using ProjBLL.Services;
using ProjWPF.ViewModels;
using ProjWPF.Classes;
using System.Windows.Controls;
using System.Linq;

namespace ProjWPF
{
    public partial class ScheduleTableWindow : Window
    {
        private readonly ScheduleService scheduleService;
        private readonly GroupService groupService;
        private readonly SubjectService subjectService;
        private readonly ClassroomService classroomService;
        public ScheduleTableWindow()
        {
            InitializeComponent();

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
            // Создали сервисы.
            scheduleService = new ScheduleService(mapper);
            groupService = new GroupService(mapper);
            subjectService = new SubjectService(mapper);
            classroomService = new ClassroomService(mapper);

            groupComboBox.ItemsSource = groupService.GetAll().Select(x => x.Name).ToList();
        }
        private void SetTable() {
            ComboBox old = groupComboBox;
           var Group = groupComboBox.SelectedValue.ToString();

           grid.Children.Clear();
            for (int i = 7; i <= 21; i++)
            {
                Label label = new Label();
                label.Content = i + ":00";
                label.FontSize = 10;
                label.FontWeight = FontWeights.Regular;
                label.HorizontalAlignment = HorizontalAlignment.Center;
                label.VerticalAlignment = VerticalAlignment.Center;

                // Помещаем на сетку.
                Grid.SetColumn(label, 0);
                Grid.SetRow(label, i-6);
                grid.Children.Add(label);
            }
            var days = new List<string>() { "Понедельник","Вторник","Среда","Четверг","Пятница"};
            for (int i = 0; i < 5; i++)
            {
                Label label = new Label();
                label.Content = days[i];
                label.FontSize = 10;
                label.FontWeight = FontWeights.Regular;
                label.HorizontalAlignment = HorizontalAlignment.Center;
                label.VerticalAlignment = VerticalAlignment.Center;

                // Помещаем на сетку.
                Grid.SetColumn(label,i + 1);
                Grid.SetRow(label, 0);
                grid.Children.Add(label);
            }

            grid.Children.Add(old);

            Title = "Расписание группы " + Group;
            var scheduleTables = scheduleService.GetTable();
            var groupSchedule = scheduleTables.Where(scheduleRow => scheduleRow.Group.Equals(Group));
            
            foreach (var item in groupSchedule)
            {
                Label label = new Label();
                label.Content = item.Classroom+"\n" + item.Subject + "\n"+item.Type;
                label.FontSize = 10;
                label.FontWeight = FontWeights.Regular;
                label.HorizontalAlignment = HorizontalAlignment.Left;
                label.VerticalAlignment = VerticalAlignment.Top;

                // Помещаем на сетку.
                Grid.SetColumn(label, GetColumnDay(item.Day));
                Grid.SetRow(label, GetRowTime(item.Time));
                grid.Children.Add(label);
            }
        }
        private int GetColumnDay(string Day)
        {
            return Day switch
            {
                "Понедельник" => 1,
                "Вторник" => 2,
                "Среда" => 3,
                "Четверг" => 4,
                "Пятница" => 5,
                _ => -1,
            };
        }
        private int GetRowTime(string Time)
        {
            return Time switch
            {
                "7:00" => 1,
                "8:00" => 2,
                "9:00" => 3,
                "10:00" => 4,
                "11:00" => 5,
                "12:00" => 6,
                "13:00" => 7,
                "14:00" => 8,
                "15:00" => 9,
                "16:00" => 10,
                "17:00" => 11,
                "18:00" => 12,
                "19:00" => 13,
                "20:00" => 14,
                "21:00" => 15,
                _ => -1,
            };
        }
        private void Change_Click(object sender, SelectionChangedEventArgs e)
        {
            SetTable();
        }
    }
}
