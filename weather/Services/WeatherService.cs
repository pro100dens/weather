using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using weather.Models;

namespace weather.Services
{
    public class WeatherService
    {
        private readonly HttpClient _httpClient = new();
        private const string ApiKey = "cP2NCSMJVXGasuAO"; 
        private const string BaseUrl = "https://my.meteoblue.com/packages/basic-day";

        public async Task<List<WeatherData>> GetTodayWeatherAsync(double lat, double lon)
        {
            var data = await GetWeatherDataAsync(lat, lon);
            if (!data.TryGetProperty("data_day", out var dayData)) return new List<WeatherData>();

            var timeArray = dayData.GetProperty("time").EnumerateArray();
            var tempArray = dayData.GetProperty("temperature_max").EnumerateArray();
            var symbolArray = dayData.GetProperty("pictocode").EnumerateArray();

            double temp = tempArray.First().GetDouble();
            int symbol = symbolArray.First().GetInt32();
            string date = timeArray.First().ToString();

            return new List<WeatherData>
            {
                new WeatherData
                {
                    Date = date,
                    Temperature = temp,
                    Condition = MapSymbolToCondition(symbol),
                    ConditionIcon = MapSymbolToIcon(symbol)
                }
            };
        }

        public async Task<List<WeatherData>> GetWeekWeatherAsync(double lat, double lon)
        {
            var data = await GetWeatherDataAsync(lat, lon);
            if (!data.TryGetProperty("data_day", out var dayData)) return new List<WeatherData>();

            var timeArray = dayData.GetProperty("time").EnumerateArray();
            var tempArray = dayData.GetProperty("temperature_max").EnumerateArray();
            var symbolArray = dayData.GetProperty("pictocode").EnumerateArray();

            var list = new List<WeatherData>();
            int count = Math.Min(timeArray.Count(), tempArray.Count());
            for (int i = 0; i < count; i++)
            {
                double temp = tempArray.ElementAt(i).GetDouble();
                int symbol = symbolArray.Count() > i ? symbolArray.ElementAt(i).GetInt32() : 0;
                string date = timeArray.ElementAt(i).ToString();

                list.Add(new WeatherData
                {
                    Date = date,
                    Temperature = temp,
                    Condition = MapSymbolToCondition(symbol),
                    ConditionIcon = MapSymbolToIcon(symbol)
                });
            }

            return list;
        }

        private async Task<JsonElement> GetWeatherDataAsync(double lat, double lon)
        {
            string url = $"{BaseUrl}?apikey={ApiKey}" +
                         $"&lat={lat.ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
                         $"&lon={lon.ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
                         "&format=json";

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.Clone();
        }

        private string MapSymbolToCondition(int code)
        {
            return code switch
            {
                1 => "Ясно",
                2 => "Малооблачно",
                3 => "Облачно",
                4 => "Пасмурно",
                5 => "Дождь",
                6 => "Снег",
                7 => "Туман",
                8 => "Гроза",
                14 => "Сильный снег",
                16 => "Сильная облачность",
                _ => "Переменная облачность"
            };
        }

        private string MapSymbolToIcon(int code)
        {
            return code switch
            {
                1 => "icon_sunny.png",
                2 => "icon_cloudy.png",
                3 => "icon_cloudy.png",
                4 => "icon_overcast.png",
                5 => "icon_rainy.png",
                6 => "icon_snowy.png",
                7 => "icon_fog.png",
                8 => "icon_thunder.png",
                14 => "icon_snowy.png",
                16 => "icon_overcast.png",
                _ => "icon_cloudy.png"
            };
        }
    }
}
