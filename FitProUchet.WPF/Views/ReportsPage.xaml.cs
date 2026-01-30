using System.Windows.Controls;
using FitProUchet.WPF.Services;
namespace FitProUchet.WPF.Views
{
    public partial class ReportsPage : Page
    {
        private readonly ApiService _api;
        public ReportsPage(ApiService api) { InitializeComponent(); _api = api; Loaded += async (s, e) => GridData.ItemsSource = await _api.GetRevenueReportAsync(); }
    }
}