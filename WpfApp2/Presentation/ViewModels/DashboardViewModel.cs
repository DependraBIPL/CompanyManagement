using System.Windows;
using System.Windows.Input;
using WpfApp2.Presentation.Views;

namespace WpfApp2.Presentation.ViewModels
{
    public class DashboardViewModel : ViewModelBase
    {
        public ICommand CreateAccountCommand { get; }
        public ICommand CreateUserCommand { get; }
        public ICommand LoadAccountCommand { get; }
        public ICommand LoadUsersCommand { get; }
        public ICommand CloseCommand { get; }

        public DashboardViewModel()
        {
            CreateAccountCommand = new RelayCommand(CreateAccount);
            CreateUserCommand = new RelayCommand(CreateUser);
            LoadAccountCommand = new RelayCommand(LoadAccount);
            LoadUsersCommand = new RelayCommand(LoadUsers);
            CloseCommand = new RelayCommand(Close);
        }

        private void CreateAccount(object parameter)
        {
            var createAccountView = new CreateAccountView();
            createAccountView.ShowDialog();
        }

        private void CreateUser(object parameter)
        {
            var createUserView = new CreateUserView();
            createUserView.ShowDialog();
        }

        private void LoadAccount(object parameter)
        {
            var accountListView = new AccountListView();
            accountListView.ShowDialog();
        }

        private void LoadUsers(object parameter)
        {
            var userListView = new UserListView();
            userListView.ShowDialog();
        }

        private void Close(object parameter)
        {
            if (parameter is Window window)
            {
                window.Close();
            }
        }
    }
}
