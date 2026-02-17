using System.Windows;
using System.Windows.Input;
using WpfApp2.Controller;
using WpfApp2.Domain.DTOs;

namespace WpfApp2.Presentation.ViewModels
{
    public class CompanyCreationViewModel : ViewModelBase
    {
        private readonly CompanyService _companyService;
        private string _name;
        private string _gstin;
        private string _state;
        private string _country;

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string GSTIN
        {
            get => _gstin;
            set => SetProperty(ref _gstin, value);
        }

        public string State
        {
            get => _state;
            set => SetProperty(ref _state, value);
        }

        public string Country
        {
            get => _country;
            set => SetProperty(ref _country, value);
        }

        public ICommand SaveCommand { get; }

        public CompanyCreationViewModel()
        {
            _companyService = new CompanyService();
            SaveCommand = new RelayCommand(Save, CanSave);
            CloseCommand = new RelayCommand(Close);
        }

        public ICommand CloseCommand { get; }

        private void Close(object parameter)
        {
            if (parameter is Window window)
            {
                window.Close();
            }
        }

        private bool CanSave(object parameter)
        {
            return !string.IsNullOrWhiteSpace(Name) &&
                   !string.IsNullOrWhiteSpace(GSTIN) &&
                   !string.IsNullOrWhiteSpace(State) &&
                   !string.IsNullOrWhiteSpace(Country);
        }

        private void Save(object parameter)
        {
            try
            {
                var dto = new CompanyDTO
                {
                    Name = Name,
                    GSTIN = GSTIN,
                    State = State,
                    Country = Country
                };

                _companyService.CreateCompany(dto);
                MessageBox.Show("Company created successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                // Close the window
                if (parameter is Window window)
                {
                    window.Close();
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error creating company: {ex.Message}\n\nPlease ensure the database is running and accessible.", 
                    "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
