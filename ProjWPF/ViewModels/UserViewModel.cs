using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.ObjectModel;
using ProjBLL.DTO;

namespace ProjWPF.ViewModels
{
    public class UserViewModel : INotifyPropertyChanged
    {
        private UserDTO? selectedUser;

        public ObservableCollection<UserDTO> Items { get; set; }

        public UserDTO? SelectedUser
        {
            get { return selectedUser; }
            set
            {
                selectedUser = value;
                OnPropertyChanged("SelectedUser");
            }
        }

        public UserViewModel()
            => Items = [];

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string prop = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}