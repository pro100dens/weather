using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using weather.Models;
using weather.Services;

namespace weather.Views
{
    public partial class TodayPage : ContentPage
    {
        private readonly WeatherService _service = new();
        private const string GeoApiKey = "152e9a85cbfb2a7c70b6538d4e7ed761";

        public TodayPage()
        {
            InitializeComponent();
        }

        private void OnSwipeLeft(object sender, SwipedEventArgs e)
        {
            TodayView.IsVisible = false;
            WeekView.IsVisible = true;
            LoadWeekWeatherAsync(CityEntry.Text?.Trim() ?? "Москва");
        }

        private void OnSwipeRight(object sender, SwipedEventArgs e)
        {
            WeekView.IsVisible = false;
            TodayView.IsVisible = true;
        }

        private async void OnShowWeatherClicked(object sender, EventArgs e)
        {
            string city = CityEntry.Text?.Trim();
            if (string.IsNullOrWhiteSpace(city))
            {
                await DisplayAlert("Ошибка", "Введите город", "OK");
                return;
            }

            var (lat, lon) = await GetCoordinatesAsync(city);
            if (lat == 0 && lon == 0)
            {
                await DisplayAlert("Ошибка", $"Не удалось найти город '{city}'", "OK");
                return;
            }

            var weather = await _service.GetTodayWeatherAsync(lat, lon);
            var today = weather.FirstOrDefault();
            if (today != null)
            {
                DateTime dt = DateTime.Parse(today.Date);
                DateLabel.Text = dt.ToString("ddd, d MMMM", new CultureInfo("ru-RU"));
                TempLabel.Text = $"{today.Temperature:F1} °C";
                CondLabel.Text = today.Condition;
                TodayIcon.Source = today.ConditionIcon;
                BackgroundImage.Source = GetBackgroundForCondition(today.Condition);
            }
        }

        private async void LoadWeekWeatherAsync(string city)
        {
            var (lat, lon) = await GetCoordinatesAsync(city);
            if (lat == 0 && lon == 0) return;

            var week = await _service.GetWeekWeatherAsync(lat, lon);

            foreach (var item in week)
            {
                if (DateTime.TryParse(item.Date, out DateTime dt))
                {
                    item.Date = dt.ToString("ddd, d MMMM", new CultureInfo("ru-RU"));
                }
            }

            WeekView.ItemsSource = week;
        }

        private async Task<(double lat, double lon)> GetCoordinatesAsync(string city)
        {
            try
            {
                using var http = new HttpClient();
                string url = $"https://api.openweathermap.org/geo/1.0/direct?q={Uri.EscapeDataString(city)}&limit=1&appid={GeoApiKey}";
                var result = await http.GetFromJsonAsync<List<GeoResult>>(url);
                var place = result?.FirstOrDefault();
                if (place != null)
                    return (place.lat, place.lon);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", $"Ошибка при получении координат: {ex.Message}", "OK");
            }

            return (0, 0);
        }

        private string GetBackgroundForCondition(string condition)
        {
            condition = condition.ToLowerInvariant();
            if (condition.Contains("гроза") || condition.Contains("thunder")) return "thunder.png";
            if (condition.Contains("облачно") && !condition.Contains("пасмурно")) return "cloudy.png";
            if (condition.Contains("пасмурно")) return "overcast.png";
            if (condition.Contains("ясно")) return "sunny.png";
            if (condition.Contains("дождь")) return "rainy.png";
            if (condition.Contains("снег")) return "snowy.png";
            if (condition.Contains("туман")) return "fog.png";

            return "default.png";
        }

        private string GetIconForCondition(string condition)
        {
            condition = condition.ToLowerInvariant();
            return condition switch
            {
                var s when s.Contains("гроза") => "icon_thunder.png",
                var s when s.Contains("облачно") && !s.Contains("пасмурно") => "icon_cloudy.png",
                var s when s.Contains("пасмурно") => "icon_overcast.png",
                var s when s.Contains("ясно") => "icon_sunny.png",
                var s when s.Contains("дождь") => "icon_rainy.png",
                var s when s.Contains("снег") => "icon_snowy.png",
                var s when s.Contains("туман") => "icon_fog.png",
                _ => "icon_sunny.png"
            };
        }

        private class GeoResult
        {
            public double lat { get; set; }
            public double lon { get; set; }
        }
    }
}
