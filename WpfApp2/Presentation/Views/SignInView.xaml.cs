using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfApp2.Presentation.Views
{
    public partial class SignInView : Window
    {
        public SignInView()
        {
            InitializeComponent();
            
            // Set focus to Login Name on load
            Loaded += (s, e) => LoginNameTextBox.Focus();
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            // Update ViewModel password in real-time to enable/disable Login button
            var viewModel = DataContext as Presentation.ViewModels.SignInViewModel;
            if (viewModel != null)
            {
                viewModel.Password = PasswordBox.Password;
            }
        }

        private void TextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                // Move to password field
                PasswordBox.Focus();
                e.Handled = true;
            }
        }

        private void PasswordBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                // Trigger login if button is enabled
                if (LoginButton.IsEnabled)
                {
                    LoginButton_Click(sender, e);
                }
                e.Handled = true;
            }
            else if (e.Key == Key.Back && PasswordBox.Password.Length == 0)
            {
                // Move back to login name field when backspace on empty password
                LoginNameTextBox.Focus();
                // Move cursor to beginning
                LoginNameTextBox.SelectionStart = 0;
                LoginNameTextBox.SelectionLength = 0;
                e.Handled = true;
            }
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            // Set password from PasswordBox to ViewModel
            var viewModel = DataContext as Presentation.ViewModels.SignInViewModel;
            if (viewModel != null)
            {
                viewModel.Password = PasswordBox.Password;
            }
        }
    }
}
