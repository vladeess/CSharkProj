using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.ObjectModel;
using ProjBLL.DTO;

namespace ProjWPF.ViewModels
{
    public class SubjectViewModel : INotifyPropertyChanged
    {
        private SubjectDTO? selectedSubject;

        public ObservableCollection<SubjectDTO> Items { get; set; }

        public SubjectDTO? SelectedSubject
        {
            get { return selectedSubject; }
            set
            {
                selectedSubject = value;
                OnPropertyChanged("SelectedSubject");
            }
        }

        public SubjectViewModel()
            => Items = [];

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string prop = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}