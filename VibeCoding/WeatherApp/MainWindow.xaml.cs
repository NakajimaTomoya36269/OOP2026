using System;
using System.Windows;
using WeatherApp.Models;
using WeatherApp.Services;
using System.Windows.Threading;

namespace WeatherApp;
public partial class MainWindow : Window {
    private readonly WeatherService _weatherService;
    private WeatherData? _lastWeather;
    private readonly DispatcherTimer _timer;
    private DateTime _lastForecastUpdate = DateTime.MinValue;

    public MainWindow() {
        InitializeComponent();

        _weatherService = new WeatherService();

        _timer = new DispatcherTimer();

        _timer.Interval = TimeSpan.FromMinutes(1);

        _timer.Tick += async (s, e) => {
            await LoadWeatherAsync();
        };

        _timer.Start();

        Loaded += async (s, e) => {
            await LoadWeatherAsync();
        };
    }

    private async Task LoadWeatherAsync() {
        try {
            var weather = await _weatherService.GetCurrentWeatherAsync();

            bool weatherChanged =
                _lastWeather == null
                || weather.Temperature != _lastWeather.Temperature
                || weather.Humidity != _lastWeather.Humidity
                || weather.WindSpeed != _lastWeather.WindSpeed
                || weather.WeatherCode != _lastWeather.WeatherCode;

            if (weatherChanged) {
                txtTemperature.Text =
                    $"気温：{weather.Temperature:F1} ℃";

                txtHumidity.Text =
                    $"湿度：{weather.Humidity} %";

                txtWindSpeed.Text =
                    $"風速：{weather.WindSpeed:F1} m/s";

                txtWeather.Text =
                    $"天気：{weather.WeatherDescription}";

                _lastWeather = weather;
            }

            // 7日間予報は取得する
            if ((DateTime.Now - _lastForecastUpdate).TotalMinutes >= 30) {
                var forecast =
                    await _weatherService.GetWeeklyForecastAsync();

                dgForecast.ItemsSource = forecast;

                _lastForecastUpdate = DateTime.Now;
            }

            txtUpdateTime.Text = $"最終更新 : {DateTime.Now:HH:mm:ss}";
        }
        catch (Exception ex) {
            MessageBox.Show(ex.Message);
        }
    }
}
