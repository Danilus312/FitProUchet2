using System.Windows.Controls;
using FitProUchet.WPF.Services;

namespace FitProUchet.WPF.Views
{
    public partial class PaymentsPage : Page
    {
        private readonly ApiService _apiService;

        public PaymentsPage(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            Loaded += async (s, e) => PaymentsDataGrid.ItemsSource = await _apiService.GetPaymentsAsync();
        }
    }
}