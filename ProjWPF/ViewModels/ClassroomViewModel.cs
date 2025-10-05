using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.ObjectModel;
using ProjBLL.DTO;

namespace ProjWPF.ViewModels
{
    public class ClassroomViewModel : INotifyPropertyChanged
    {
        private ClassroomDTO? selectedClassroom;

        public ObservableCollection<ClassroomDTO> Items { get; set; }

        public ClassroomDTO? SelectedClassroom
        {
            get { return selectedClassroom; }
            set
            {
                selectedClassroom = value;
                OnPropertyChanged("SelectedClassroom");
            }
        }

        public ClassroomViewModel()
            => Items = [];

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string prop = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}