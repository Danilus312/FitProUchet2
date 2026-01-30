using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using FitProUchet.WPF.Services;

namespace FitProUchet.WPF.Views
{
    public partial class ClientsPage : Page
    {
        private readonly ApiService _apiService;
        private List<ClientDto> _allClients = new();

        public ClientsPage(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            Loaded += async (s, e) => await LoadClientsAsync();
        }

        private async Task LoadClientsAsync()
        {
            try
            {
                _allClients = await _apiService.GetClientsAsync();
                ClientsDataGrid.ItemsSource = _allClients;
                TotalCountText.Text = _allClients.Count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = SearchBox.Text.ToLower();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                ClientsDataGrid.ItemsSource = _allClients;
            }
            else
            {
                var filtered = _allClients.Where(c =>
                    c.FullName.ToLower().Contains(searchText) ||
                    c.Phone.Contains(searchText) ||
                    c.Email.ToLower().Contains(searchText)).ToList();
                ClientsDataGrid.ItemsSource = filtered;
            }

            var count = (ClientsDataGrid.ItemsSource as IEnumerable<ClientDto>)?.Count() ?? 0;
            TotalCountText.Text = count.ToString();
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            await LoadClientsAsync();
        }

        private async void AddClientButton_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddClientWindow(_apiService);
            if (addWindow.ShowDialog() == true)
            {
                // Если окно вернуло true (успех), обновляем список
                await LoadClientsAsync();
            }
        }

        private void ClientsDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ClientsDataGrid.SelectedItem is ClientDto client)
            {
                MessageBox.Show($"Выбран клиент: {client.FullName}");
            }
        }
    }
}