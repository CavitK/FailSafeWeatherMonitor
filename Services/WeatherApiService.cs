
using System.Globalization;
using System.Text.Json;
using FailSafeWeatherMonitor.Data;
using FailSafeWeatherMonitor.Models;

namespace FailSafeWeatherMonitor.Services
{
    public class WeatherApiService
    {
        private readonly WeatherDbContext _dbContext;

        public WeatherApiService(WeatherDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void HämtaAktuellVäderdata()
        {
            try
            {
                string url = "https://api.open-meteo.com/v1/forecast?latitude=59.8586&longitude=17.6389&current=temperature_2m,relative_humidity_2m&timezone=auto";

                using HttpClient client = new HttpClient();

                client.Timeout = TimeSpan.FromSeconds(15);

                HttpResponseMessage svar = client.GetAsync(url)
                    .GetAwaiter()
                    .GetResult();

                svar.EnsureSuccessStatusCode();

                string jsonText = svar.Content.ReadAsStringAsync()
                    .GetAwaiter()
                    .GetResult();

                using JsonDocument dokument = JsonDocument.Parse(jsonText);

                JsonElement aktuellData = dokument.RootElement
                    .GetProperty("current");

                if (!aktuellData.GetProperty("temperature_2m")
                    .TryGetDouble(out double temperatur))
                {
                    throw new Exception("Temperaturen saknas i API-svaret.");
                }

                if (!aktuellData.GetProperty("relative_humidity_2m")
                    .TryGetDouble(out double luftfuktighet))
                {
                    throw new Exception("Luftfuktigheten saknas i API-svaret.");
                }

                if (!double.IsFinite(temperatur) ||
                    temperatur < -50 || temperatur > 60)
                {
                    throw new Exception("Temperaturen är orimlig.");
                }

                if (!double.IsFinite(luftfuktighet) ||
                    luftfuktighet < 0 || luftfuktighet > 100)
                {
                    throw new Exception("Luftfuktigheten är orimlig.");
                }

                string? tidsstämpel = aktuellData
                    .GetProperty("time")
                    .GetString();

                if (!DateTime.TryParse(
                    tidsstämpel,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime datum))
                {
                    throw new Exception("Felaktig tid från API.");
                }

                string station = "Uppsala_Teknat";

                bool finnsRedan = _dbContext.WeatherDataPoints.Any(w =>
                    w.StationName == station &&
                    w.Timestamp == datum);

                if (finnsRedan)
                {
                    Console.WriteLine("Väderdata finns redan i databasen.");
                    return;
                }

                var väderdata = new WeatherDataPoint
                {
                    StationName = station,
                    Timestamp = datum,
                    Temperature = temperatur,
                    Humidity = luftfuktighet,
                    DataSource = "Open-Meteo API"
                };

                _dbContext.WeatherDataPoints.Add(väderdata);

                _dbContext.SaveChanges();

                Console.WriteLine("Aktuell väderdata har hämtats!");
                Console.WriteLine($"Station: {station}");
                Console.WriteLine($"Temperatur: {temperatur} °C");
                Console.WriteLine($"Luftfuktighet: {luftfuktighet} %");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Kunde inte hämta väderdata från API:");
                Console.WriteLine(ex.Message);
            }
        }
    }
}
