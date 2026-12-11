using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Xml.Linq;

namespace SharpiesMenu.Services;

public sealed class ExternalFeeds
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(12) };

    public async Task<List<string>> WeatherAsync(string city)
    {
        if (string.IsNullOrWhiteSpace(city)) return ["Set a city in Settings first."];
        var geoUrl = "https://geocoding-api.open-meteo.com/v1/search?name=" + Uri.EscapeDataString(city) + "&count=1&language=en&format=json";
        using var geoDoc = JsonDocument.Parse(await Http.GetStringAsync(geoUrl));
        if (!geoDoc.RootElement.TryGetProperty("results", out var results) || results.GetArrayLength() == 0)
            return ["City not found. Check the spelling in Settings."];
        var place = results[0]; var lat = place.GetProperty("latitude").GetDouble(); var lon = place.GetProperty("longitude").GetDouble();
        var label = place.GetProperty("name").GetString() ?? city;
        var url = $"https://api.open-meteo.com/v1/forecast?latitude={lat.ToString(CultureInfo.InvariantCulture)}&longitude={lon.ToString(CultureInfo.InvariantCulture)}&current=temperature_2m,relative_humidity_2m,apparent_temperature,precipitation,weather_code,wind_speed_10m&daily=temperature_2m_max,temperature_2m_min,precipitation_probability_max&temperature_unit=fahrenheit&wind_speed_unit=mph&precipitation_unit=inch&timezone=auto&forecast_days=3";
        using var doc = JsonDocument.Parse(await Http.GetStringAsync(url)); var root = doc.RootElement; var cur = root.GetProperty("current"); var daily = root.GetProperty("daily");
        var lines = new List<string> { $"{label}  •  {cur.GetProperty("temperature_2m").GetDouble():0}°F (feels like {cur.GetProperty("apparent_temperature").GetDouble():0}°F)", $"Humidity: {cur.GetProperty("relative_humidity_2m").GetInt32()}%  •  Wind: {cur.GetProperty("wind_speed_10m").GetDouble():0} mph  •  Precipitation: {cur.GetProperty("precipitation").GetDouble():0.00} in" };
        var dates = daily.GetProperty("time"); var highs = daily.GetProperty("temperature_2m_max"); var lows = daily.GetProperty("temperature_2m_min"); var rain = daily.GetProperty("precipitation_probability_max");
        for (var i = 0; i < dates.GetArrayLength(); i++) lines.Add($"{dates[i].GetString()}  •  High {highs[i].GetDouble():0}°F / Low {lows[i].GetDouble():0}°F  •  Rain chance {rain[i].GetInt32()}%");
        return lines;
    }

    public async Task<List<string>> NewsAsync()
    {
        var xml = await Http.GetStringAsync("https://news.google.com/rss?hl=en-US&gl=US&ceid=US:en");
        var doc = XDocument.Parse(xml);
        return doc.Descendants("item").Take(20).Select(x => $"{(string?)x.Element("title")}\n{(string?)x.Element("link")}").ToList();
    }
}
