using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using WpfApp2.Controller;
using WpfApp2.Domain;
using WpfApp2.Domain.DTOs;
using WpfApp2.Presentation.Views;

namespace WpfApp2.Presentation.ViewModels
{
    public class CompanyListViewModel : ViewModelBase
    {
        private readonly CompanyService _companyService;
        private readonly UserService _userService;
        private ObservableCollection<CompanyDTO> _companies;
        private CompanyDTO _selectedCompany;

        public ObservableCollection<CompanyDTO> Companies
        {
            get => _companies;
            set => SetProperty(ref _companies, value);
        }

        public CompanyDTO SelectedCompany
        {
            get => _selectedCompany;
            set => SetProperty(ref _selectedCompany, value);
        }

        public ICommand OpenCommand { get; }

        public CompanyListViewModel()
        {
            _companyService = new CompanyService();
            _userService = new UserService();
            _userService = new UserService();
            OpenCommand = new RelayCommand(Open, CanOpen);
            CloseCommand = new RelayCommand(Close);

            LoadCompanies();
        }

        public ICommand CloseCommand { get; }

        private void Close(object parameter)
        {
            if (parameter is Window window)
            {
                window.Close();
            }
        }

        private void LoadCompanies()
        {
            try
            {
                var companies = _companyService.GetAllCompanies();
                Companies = new ObservableCollection<CompanyDTO>(companies);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error loading companies: {ex.Message}\n\nPlease ensure the database is running and accessible.", 
                    "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Companies = new ObservableCollection<CompanyDTO>();
            }
        }

        private bool CanOpen(object parameter)
        {
            return SelectedCompany != null;
        }

        private void Open(object parameter)
        {
            if (SelectedCompany == null) return;

            // Set global company ID
            GlobalVariables.Company_Id = SelectedCompany.Id;
            GlobalVariables.User_Id = 0; // Reset user ID

            // Check if company has users
            bool hasUsers = _userService.HasUsers(SelectedCompany.Id);

            Window currentWindow = parameter as Window;

            if (hasUsers)
            {
                // Open SignIn view
                var signInView = new SignInView();
                signInView.ShowDialog();
            }
            else
            {
                // Open Dashboard directly
                var dashboardView = new DashboardView();
                dashboardView.ShowDialog();
            }

            // Refresh the list after returning
            LoadCompanies();
        }
    }
}
