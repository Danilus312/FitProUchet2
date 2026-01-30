using System.Windows;
using System.Windows.Controls;
using FitProUchet.WPF.Services;

namespace FitProUchet.WPF.Views
{
    public partial class SchedulePage : Page
    {
        private readonly ApiService _apiService;

        public SchedulePage(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            Loaded += async (s, e) => await LoadData();
        }

        private async Task LoadData()
        {
            try
            {
                var list = await _apiService.GetSchedulesAsync();
                ScheduleDataGrid.ItemsSource = list;

                if (list.Count > 0) EmptyText.Visibility = Visibility.Collapsed;
                else { EmptyText.Text = "Расписание пусто"; EmptyText.Visibility = Visibility.Visible; }
            }
            catch
            {
                EmptyText.Text = "Ошибка загрузки данных";
            }
        }
    }
}