using System.Windows;
using System.Windows.Input;
using WpfApp2.Controller;
using WpfApp2.Domain;
using WpfApp2.Presentation.Views;

namespace WpfApp2.Presentation.ViewModels
{
    public class SignInViewModel : ViewModelBase
    {
        private readonly UserService _userService;
        private string _loginName;
        private string _password;

        public string LoginName
        {
            get => _loginName;
            set => SetProperty(ref _loginName, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public ICommand LoginCommand { get; }

        public SignInViewModel()
        {
            _userService = new UserService();
            LoginCommand = new RelayCommand(Login, CanLogin);
        }

        private bool CanLogin(object parameter)
        {
            return !string.IsNullOrWhiteSpace(LoginName) &&
                   !string.IsNullOrWhiteSpace(Password);
        }

        private void Login(object parameter)
        {
            var user = _userService.AuthenticateUser(LoginName, Password, GlobalVariables.Company_Id);

            if (user != null)
            {
                // Set global user ID
                GlobalVariables.User_Id = user.Id;

                // Close SignIn window
                if (parameter is Window window)
                {
                    window.DialogResult = true;
                    window.Close();
                }

                // Open Dashboard
                var dashboardView = new DashboardView();
                dashboardView.ShowDialog();
            }
            else
            {
                MessageBox.Show("Invalid login credentials!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
