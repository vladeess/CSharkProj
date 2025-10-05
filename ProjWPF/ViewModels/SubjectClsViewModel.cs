using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.ObjectModel;
using ProjBLL.DTO;

namespace ProjWPF.ViewModels
{
    public class SubjectClsViewModel : INotifyPropertyChanged
    {
        private SubjectClsDTO? selectedSubjectCls;

        public ObservableCollection<SubjectClsDTO> Items { get; set; }

        public SubjectClsDTO? SelectedSubjectCls
        {
            get { return selectedSubjectCls; }
            set
            {
                selectedSubjectCls = value;
                OnPropertyChanged("SelectedSubjectCls");
            }
        }

        public SubjectClsViewModel()
            => Items = [];

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string prop = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}