using System.Windows;
using System.Windows.Controls;
using FitProUchet.WPF.Services;
using FitProUchet.WPF.ViewModels;

namespace FitProUchet.WPF.Views
{
    public partial class MainWindow : Window
    {
        private readonly LoginViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();

            var apiService = new ApiService();
            _viewModel = new LoginViewModel(apiService, this, SetLoading, SetError);
            DataContext = _viewModel;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is PasswordBox passwordBox)
            {
                _viewModel.Password = passwordBox.Password;
            }
        }

        private void SetLoading(bool isLoading)
        {
            LoadingBar.Visibility = isLoading ? Visibility.Visible : Visibility.Collapsed;
            LoginButton.IsEnabled = !isLoading;
        }

        private void SetError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = string.IsNullOrEmpty(message) ? Visibility.Collapsed : Visibility.Visible;
        }
    }
}