using System.Windows.Controls;
using FitProUchet.WPF.Services;

namespace FitProUchet.WPF.Views
{
    public partial class DashboardPage : Page
    {
        // Добавляем поле и параметр в конструктор
        private readonly ApiService _apiService;

        public DashboardPage(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
        }
    }
}