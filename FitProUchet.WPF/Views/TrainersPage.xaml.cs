using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using FitProUchet.WPF.Services;

namespace FitProUchet.WPF.Views
{
    public partial class TrainersPage : Page
    {
        private readonly ApiService _apiService;

        public TrainersPage(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            Loaded += async (s, e) => await LoadTrainers();
        }

        private async Task LoadTrainers()
        {
            try
            {
                var trainers = await _apiService.GetTrainersAsync();

                if (trainers.Count > 0)
                {
                    TrainersList.ItemsSource = trainers;
                    EmptyText.Visibility = Visibility.Collapsed;
                }
                else
                {
                    TrainersList.ItemsSource = null;
                    EmptyText.Text = "Тренеры не найдены";
                    EmptyText.Visibility = Visibility.Visible;
                }
            }
            catch
            {
                EmptyText.Text = "Ошибка загрузки";
            }
        }
    }
}