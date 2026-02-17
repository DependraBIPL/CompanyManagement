using System.Windows;
using System.Windows.Input;
using WpfApp2.Controller;
using WpfApp2.Domain;
using WpfApp2.Domain.DTOs;

namespace WpfApp2.Presentation.ViewModels
{
    public class CreateUserViewModel : ViewModelBase
    {
        private readonly UserService _userService;
        private string _name;
        private string _password;

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public ICommand SaveCommand { get; }

        public CreateUserViewModel()
        {
            _userService = new UserService();
            SaveCommand = new RelayCommand(Save, CanSave);
        }

        private bool CanSave(object parameter)
        {
            return !string.IsNullOrWhiteSpace(Name) &&
                   !string.IsNullOrWhiteSpace(Password);
        }

        private void Save(object parameter)
        {
            var dto = new UserDTO
            {
                Name = Name,
                Password = Password,
                CompanyId = GlobalVariables.Company_Id
            };

            _userService.CreateUser(dto);
            MessageBox.Show("User created successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

            // Close the window
            if (parameter is Window window)
            {
                window.Close();
            }
        }
    }
}
