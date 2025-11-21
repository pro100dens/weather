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
    public partial class WeekPage : ContentPage
    {
        private readonly WeatherService _service = new();
        private readonly string _city;
        private const string GeoApiKey = "152e9a85cbfb2a7c70b6538d4e7ed761";

        public WeekPage(string city)
        {
            InitializeComponent();
            _city = city;
            LoadData();
        }

        private async void LoadData()
        {
            var (lat, lon) = await GetCoordinatesAsync(_city);
            if (lat == 0 && lon == 0)
            {
                await DisplayAlert("Ошибка", $"Не удалось найти город '{_city}'", "OK");
                return;
            }

            var week = await _service.GetWeekWeatherAsync(lat, lon);

            foreach (var item in week)
            {
                if (DateTime.TryParse(item.Date, out DateTime dt))
                {
                    item.Date = dt.ToString("ddd, d MMMM", new CultureInfo("ru-RU"));
                }
            }

            WeatherList.ItemsSource = week;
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

        private class GeoResult
        {
            public double lat { get; set; }
            public double lon { get; set; }
        }
    }
}
