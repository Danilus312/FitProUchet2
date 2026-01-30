using System.Windows;
using System.Windows.Controls;
using FitProUchet.WPF.Services;

namespace FitProUchet.WPF.Views
{
    public partial class DashboardWindow : Window
    {
        private readonly ApiService _apiService;

        // Конструктор окна. Сюда передаются данные при входе (кто вошел).
        public DashboardWindow(ApiService apiService, string userName, string userRole)
        {
            InitializeComponent();

            _apiService = apiService;

            // Заполняем имя и роль из параметров (элементы из XAML)
            UserNameText.Text = userName;
            UserRoleText.Text = userRole;

            // При открытии окна сразу выбираем первый пункт меню (Главная)
            MenuList.SelectedIndex = 0;
        }

        // Логика переключения вкладок меню
        private void MenuList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Проверяем, что выбран именно элемент списка
            if (MenuList.SelectedItem is ListBoxItem item)
            {
                // Получаем Tag из XAML (Dashboard, Clients, Trainers...)
                var tag = item.Tag?.ToString();

                // Обновляем заголовок страницы
                // item.Content вернет "🏠  Главная". Substring(4) уберет иконку и пробелы.
                if (item.Content != null)
                {
                    string content = item.Content.ToString()!;
                    // Проверка, чтобы не вылететь, если строка короче 4 символов
                    PageTitle.Text = content.Length > 4 ? content.Substring(4) : content;
                }

                // Переключаем содержимое фрейма (ContentFrame)
                switch (tag)
                {
                    case "Dashboard":
                        ContentFrame.Content = new DashboardPage(_apiService);
                        break;

                    case "Clients":
                        ContentFrame.Content = new ClientsPage(_apiService);
                        break;

                    case "Trainers":
                        ContentFrame.Content = new TrainersPage(_apiService);
                        break;

                    case "Schedule":
                        ContentFrame.Content = new SchedulePage(_apiService);
                        break;

                    case "Payments":
                        ContentFrame.Content = new PaymentsPage(_apiService);
                        break;

                    case "Reports":
                        ContentFrame.Content = new ReportsPage(_apiService);
                        break;

                    default:
                        // Заглушка, если страница не найдена
                        ContentFrame.Content = new TextBlock
                        {
                            Text = "Страница не найдена",
                            FontSize = 24,
                            HorizontalAlignment = HorizontalAlignment.Center,
                            VerticalAlignment = VerticalAlignment.Center
                        };
                        break;
                }
            }
        }

        // Логика кнопки "Выход"
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            // 1. Очищаем токен в сервисе
            _apiService.ClearToken();

            // 2. Открываем окно входа
            var loginWindow = new MainWindow();
            loginWindow.Show();

            // 3. Закрываем текущее окно
            Close();
        }
    }
}