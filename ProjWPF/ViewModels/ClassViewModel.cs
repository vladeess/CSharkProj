using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.ObjectModel;
using ProjBLL.DTO;

namespace ProjWPF.ViewModels
{
    public class ClassViewModel : INotifyPropertyChanged
    {
        private ClsDTO? selectedClass;

        public ObservableCollection<ClsDTO> Items { get; set; }

        public ClsDTO? SelectedClass
        {
            get { return selectedClass; }
            set
            {
                selectedClass = value;
                OnPropertyChanged("SelectedClass");
            }
        }

        public ClassViewModel()
            => Items = [];

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string prop = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}