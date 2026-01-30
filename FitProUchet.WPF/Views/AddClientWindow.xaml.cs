using System;
using System.Windows;
using FitProUchet.WPF.Services;

namespace FitProUchet.WPF.Views
{
    public partial class AddClientWindow : Window
    {
        private readonly ApiService _apiService;

        public AddClientWindow(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            Loaded += async (s, e) => CbBranch.ItemsSource = await _apiService.GetBranchesAsync();
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Простая валидация
            if (string.IsNullOrWhiteSpace(TbLastName.Text) ||
                string.IsNullOrWhiteSpace(TbFirstName.Text) ||
                string.IsNullOrWhiteSpace(TbPhone.Text) ||
                DpBirthDate.SelectedDate == null ||
                CbBranch.SelectedValue == null)
            {
                MessageBox.Show("Заполните обязательные поля (Фамилия, Имя, Телефон, Дата рождения, Филиал)");
                return;
            }

            var dto = new CreateClientDto
            {
                LastName = TbLastName.Text,
                FirstName = TbFirstName.Text,
                MidName = TbMidName.Text,
                Phone = TbPhone.Text,
                Email = TbEmail.Text,
                BirthDate = DpBirthDate.SelectedDate.Value,
                BranchId = (int)CbBranch.SelectedValue
            };

            var result = await _apiService.CreateClientAsync(dto);

            if (result.Success)
            {
                MessageBox.Show("Клиент успешно добавлен!");
                DialogResult = true; // Закрыть окно и вернуть успех
            }
            else
            {
                MessageBox.Show($"Ошибка: {result.Message}");
            }
        }
    }
}