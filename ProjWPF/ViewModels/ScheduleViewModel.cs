using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.ObjectModel;
using ProjBLL.DTO;

namespace ProjWPF.ViewModels
{
    public class ScheduleViewModel : INotifyPropertyChanged
    {
        private ScheduleDTO? selectedSchedule;

        public ObservableCollection<ScheduleDTO> Items { get; set; }

        public ScheduleDTO? SelectedSchedule
        {
            get { return selectedSchedule; }
            set
            {
                selectedSchedule = value;
                OnPropertyChanged("SelectedSchedule");
            }
        }

        public ScheduleViewModel()
            => Items = [];

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string prop = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}