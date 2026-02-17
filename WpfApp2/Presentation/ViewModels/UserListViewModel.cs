using System.Collections.ObjectModel;
using WpfApp2.Controller;
using WpfApp2.Domain;
using WpfApp2.Domain.DTOs;

namespace WpfApp2.Presentation.ViewModels
{
    public class UserListViewModel : ViewModelBase
    {
        private readonly UserService _userService;
        private ObservableCollection<UserDTO> _users;

        public ObservableCollection<UserDTO> Users
        {
            get => _users;
            set => SetProperty(ref _users, value);
        }

        public UserListViewModel()
        {
            _userService = new UserService();
            LoadUsers();
        }

        private void LoadUsers()
        {
            var users = _userService.GetAllUsersByCompany(GlobalVariables.Company_Id);
            Users = new ObservableCollection<UserDTO>(users);
        }
    }
}
