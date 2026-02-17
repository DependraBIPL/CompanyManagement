using System.Collections.ObjectModel;
using WpfApp2.Controller;
using WpfApp2.Domain;
using WpfApp2.Domain.DTOs;

namespace WpfApp2.Presentation.ViewModels
{
    public class AccountListViewModel : ViewModelBase
    {
        private readonly AccountService _accountService;
        private ObservableCollection<AccountDTO> _accounts;

        public ObservableCollection<AccountDTO> Accounts
        {
            get => _accounts;
            set => SetProperty(ref _accounts, value);
        }

        public AccountListViewModel()
        {
            _accountService = new AccountService();
            LoadAccounts();
        }

        private void LoadAccounts()
        {
            // If user is logged in (User_Id > 0), show only that user's accounts
            // Otherwise, show all accounts for the company
            if (GlobalVariables.User_Id > 0)
            {
                var accounts = _accountService.GetAccountsByUser(GlobalVariables.User_Id);
                Accounts = new ObservableCollection<AccountDTO>(accounts);
            }
            else
            {
                var accounts = _accountService.GetAccountsByCompany(GlobalVariables.Company_Id);
                Accounts = new ObservableCollection<AccountDTO>(accounts);
            }
        }
    }
}
