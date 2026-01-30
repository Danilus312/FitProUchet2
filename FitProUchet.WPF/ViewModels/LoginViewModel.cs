using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using FitProUchet.WPF.Services;
using FitProUchet.WPF.Views;

namespace FitProUchet.WPF.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;
        private readonly Window _window;
        private readonly Action<bool> _setLoading;
        private readonly Action<string> _setError;

        private string _email = "";
        private string _password = "";

        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public ICommand LoginCommand { get; }

        public LoginViewModel(ApiService apiService, Window window, Action<bool> setLoading, Action<string> setError)
        {
            _apiService = apiService;
            _window = window;
            _setLoading = setLoading;
            _setError = setError;
            LoginCommand = new AsyncRelayCommand(LoginAsync);
        }

        private async Task LoginAsync(object? parameter)
        {
            if (string.IsNullOrWhiteSpace(Email))
            {
                _setError("Введите email");
                return;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                _setError("Введите пароль");
                return;
            }

            _setError("");
            _setLoading(true);

            try
            {
                var result = await _apiService.LoginAsync(Email, Password);

                if (result != null && result.Success)
                {
                    _apiService.SetToken(result.Token);

                    var mainWindow = new DashboardWindow(_apiService, result.FullName, result.Role);
                    mainWindow.Show();
                    _window.Close();
                }
                else
                {
                    _setError(result?.Message ?? "Ошибка входа");
                }
            }
            catch (Exception ex)
            {
                _setError($"Ошибка: {ex.Message}");
            }
            finally
            {
                _setLoading(false);
            }
        }
    }
}