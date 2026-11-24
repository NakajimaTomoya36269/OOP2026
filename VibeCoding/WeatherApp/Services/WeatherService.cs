using System.Net.Http;
using System.Text.Json;
using WeatherApp.Models;
using System.Collections.Generic;

namespace WeatherApp.Services;
public class WeatherService {
    private readonly HttpClient _httpClient;

    public WeatherService() {
        _httpClient = new HttpClient();
    }

    public async Task<WeatherData> GetCurrentWeatherAsync() {
        string url =
            "https://api.open-meteo.com/v1/forecast" +
            "?latitude=35.6895" +
            "&longitude=139.6917" +
            "&current=temperature_2m,relative_humidity_2m,wind_speed_10m,weather_code";

        string json = await _httpClient.GetStringAsync(url);

        using JsonDocument document = JsonDocument.Parse(json);

        double temperature = document.RootElement
                                .GetProperty("current")
                                .GetProperty("temperature_2m")
                                .GetDouble();

        int humidity = document.RootElement
                        .GetProperty("current")
                        .GetProperty("relative_humidity_2m")
                        .GetInt32();

        double windSpeed = document.RootElement
                            .GetProperty("current")
                            .GetProperty("wind_speed_10m")
                            .GetDouble();

        int weatherCode = document.RootElement
                            .GetProperty("current")
                            .GetProperty("weather_code")
                            .GetInt32();

        return new WeatherData {
            Temperature = temperature,
            Humidity = humidity,
            WindSpeed = windSpeed,
            WeatherCode = weatherCode,
            WeatherDescription = GetWeatherDescription(weatherCode)
        };
    }

    private string GetWeatherDescription(int code) {
        return code switch {
            0 => "快晴",
            1 => "晴れ",
            2 => "一部曇り",
            3 => "曇り",

            45 => "霧",
            48 => "着氷性の霧",

            51 => "弱い霧雨",
            53 => "霧雨",
            55 => "強い霧雨",

            61 => "弱い雨",
            63 => "雨",
            65 => "強い雨",

            71 => "弱い雪",
            73 => "雪",
            75 => "大雪",

            80 => "にわか雨",
            81 => "強いにわか雨",
            82 => "激しいにわか雨",

            95 => "雷雨",

            _ => "不明"
        };
    }

    public async Task<List<ForecastDay>> GetWeeklyForecastAsync() {
        string url =
            "https://api.open-meteo.com/v1/forecast" +
            "?latitude=35.6895" +
            "&longitude=139.6917" +
            "&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max" +
            "&timezone=Asia%2FTokyo";

        string json = await _httpClient.GetStringAsync(url);

        using JsonDocument document = JsonDocument.Parse(json);

        var daily = document.RootElement.GetProperty("daily");

        var dates =
            daily.GetProperty("time")
                 .EnumerateArray()
                 .Select(x => x.GetString())
                 .ToList();

        var maxTemps =
            daily.GetProperty("temperature_2m_max")
                 .EnumerateArray()
                 .Select(x => x.GetDouble())
                 .ToList();

        var minTemps =
            daily.GetProperty("temperature_2m_min")
                 .EnumerateArray()
                 .Select(x => x.GetDouble())
                 .ToList();

        var rainChance =
            daily.GetProperty("precipitation_probability_max")
                 .EnumerateArray()
                 .Select(x => x.GetInt32())
                 .ToList();

        var weatherCodes =
            daily.GetProperty("weather_code")
                 .EnumerateArray()
                 .Select(x => x.GetInt32())
                 .ToList();

        List<ForecastDay> forecast = new();

        for (int i = 0; i < dates.Count; i++) {
            forecast.Add(new ForecastDay {
                Date = DateTime.Parse(dates[i]!).ToString("MM/dd"),

                MaxTemperature = maxTemps[i],

                MinTemperature = minTemps[i],

                PrecipitationProbability = rainChance[i],

                WeatherCode = weatherCodes[i],

                WeatherDescription =
                    GetWeatherDescription(weatherCodes[i])
            });
        }

        return forecast;
    }
}
