using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.ObjectModel;
using ProjBLL.DTO;

namespace ProjWPF.ViewModels
{
    public class GroupViewModel : INotifyPropertyChanged
    {
        private GroupDTO? selectedGroup;

        public ObservableCollection<GroupDTO> Items { get; set; }

        public GroupDTO? SelectedGroup
        {
            get { return selectedGroup; }
            set
            {
                selectedGroup = value;
                OnPropertyChanged("SelectedGroup");
            }
        }

        public GroupViewModel()
            => Items = [];

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string prop = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}