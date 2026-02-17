using System.Windows;
using System.Windows.Input;
using WpfApp2.Controller;
using WpfApp2.Domain;
using WpfApp2.Domain.DTOs;

namespace WpfApp2.Presentation.ViewModels
{
    public class CreateAccountViewModel : ViewModelBase
    {
        private readonly AccountService _accountService;
        private string _name;
        private string _group;
        private decimal _balance;

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string Group
        {
            get => _group;
            set => SetProperty(ref _group, value);
        }

        public decimal Balance
        {
            get => _balance;
            set => SetProperty(ref _balance, value);
        }

        public ICommand SaveCommand { get; }

        public CreateAccountViewModel()
        {
            _accountService = new AccountService();
            SaveCommand = new RelayCommand(Save, CanSave);
        }

        private bool CanSave(object parameter)
        {
            return !string.IsNullOrWhiteSpace(Name) &&
                   !string.IsNullOrWhiteSpace(Group);
        }

        private void Save(object parameter)
        {
            var dto = new AccountDTO
            {
                Name = Name,
                Group = Group,
                Balance = Balance,
                UserId = GlobalVariables.User_Id == 0 ? (int?)null : GlobalVariables.User_Id,
                CompanyId = GlobalVariables.Company_Id
            };

            _accountService.CreateAccount(dto);
            MessageBox.Show("Account created successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

            // Close the window
            if (parameter is Window window)
            {
                window.Close();
            }
        }
    }
}
