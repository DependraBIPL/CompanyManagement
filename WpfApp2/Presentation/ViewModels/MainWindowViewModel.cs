using System.Windows.Input;
using WpfApp2.Presentation.Views;

namespace WpfApp2.Presentation.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        public ICommand CreateCompanyCommand { get; }
        public ICommand LoadCompanyCommand { get; }

        public MainWindowViewModel()
        {
            CreateCompanyCommand = new RelayCommand(CreateCompany);
            LoadCompanyCommand = new RelayCommand(LoadCompany);
        }

        private void CreateCompany(object parameter)
        {
            var companyCreationView = new CompanyCreationView();
            companyCreationView.ShowDialog();
        }

        private void LoadCompany(object parameter)
        {
            var companyListView = new CompanyListView();
            companyListView.ShowDialog();
        }
    }
}
