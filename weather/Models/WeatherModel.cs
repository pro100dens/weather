using System;

namespace weather.Models
{
    public class WeatherData
    {
        public string Date { get; set; } = string.Empty;
        public double Temperature { get; set; }
        public string Condition { get; set; } = string.Empty;

        public string ConditionIcon { get; set; } = string.Empty;

        public string DateFormatted
        {
            get
            {
                if (DateTime.TryParse(Date, out var dt))
                {
                    return dt.ToString("ddd, dd MMM", new System.Globalization.CultureInfo("ru-RU"));
                }
                return Date;
            }
        }
    }
}
