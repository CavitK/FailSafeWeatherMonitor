
using System.Globalization;
using System.Text.Json;
using FailSafeWeatherMonitor.Data;
using FailSafeWeatherMonitor.Models;

namespace FailSafeWeatherMonitor.Services
{
    public class JsonImportService
    {
        private readonly WeatherDbContext _dbContext;

        public JsonImportService(WeatherDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void ImporteraJson(string filsökväg)
        {
            int importerade = 0;
            int avvisade = 0;

            var felaktigaRader = new List<string>();
            var användaNycklar = new HashSet<string>();

            try
            {
                var befintligaPoster = _dbContext.WeatherDataPoints
                    .Select(w => new { w.StationName, w.Timestamp })
                    .ToList();

                foreach (var post in befintligaPoster)
                {
                    användaNycklar.Add(
                        $"{post.StationName}|{post.Timestamp:O}");
                }

                string jsonText = File.ReadAllText(filsökväg);

                using JsonDocument dokument = JsonDocument.Parse(jsonText);

                if (dokument.RootElement.ValueKind != JsonValueKind.Array)
                {
                    throw new Exception("JSON-filen måste innehålla en lista.");
                }

                foreach (JsonElement rad in dokument.RootElement.EnumerateArray())
                {
                    string rådata = rad.GetRawText();

                    try
                    {
                        if (rad.ValueKind != JsonValueKind.Object)
                        {
                            throw new Exception("Felaktigt JSON-objekt");
                        }

                        string? station = rad.GetProperty("StationName").GetString();
                        string? tidsstämpel = rad.GetProperty("Timestamp").GetString();

                        if (string.IsNullOrWhiteSpace(station))
                        {
                            throw new Exception("Station saknas");
                        }

                        if (!DateTime.TryParseExact(
                            tidsstämpel,
                            "yyyy-MM-dd HH:mm:ss",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out DateTime datum))
                        {
                            throw new Exception("Felaktigt datum");
                        }

                        if (!rad.GetProperty("Temperature")
                            .TryGetDouble(out double temperatur))
                        {
                            throw new Exception("Felaktig temperatur");
                        }

                        if (!rad.GetProperty("Humidity")
                            .TryGetDouble(out double luftfuktighet))
                        {
                            throw new Exception("Felaktig luftfuktighet");
                        }

                        if (!double.IsFinite(temperatur) ||
                            temperatur < -50 || temperatur > 60)
                        {
                            throw new Exception("Temperaturen är orimlig");
                        }

                        if (!double.IsFinite(luftfuktighet) ||
                            luftfuktighet < 0 || luftfuktighet > 100)
                        {
                            throw new Exception("Luftfuktigheten är orimlig");
                        }

                        string nyckel = $"{station}|{datum:O}";

                        if (!användaNycklar.Add(nyckel))
                        {
                            continue;
                        }

                        var väderdata = new WeatherDataPoint
                        {
                            StationName = station,
                            Timestamp = datum,
                            Temperature = temperatur,
                            Humidity = luftfuktighet,
                            DataSource = "JSON Import"
                        };

                        _dbContext.WeatherDataPoints.Add(väderdata);

                        importerade++;
                    }
                    catch
                    {
                        felaktigaRader.Add(rådata);
                        avvisade++;
                    }
                }

                _dbContext.SaveChanges();

                Console.WriteLine();
                Console.WriteLine("Importen är klar!");
                Console.WriteLine($"Importerade poster: {importerade}");
                Console.WriteLine($"Avvisade poster: {avvisade}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ett fel uppstod vid importen:");
                Console.WriteLine(ex.Message);
            }
            finally
            {
                try
                {
                    string loggSökväg = Path.Combine(
                        AppContext.BaseDirectory,
                        "bad_data.log");

                    File.WriteAllLines(loggSökväg, felaktigaRader);

                    Console.WriteLine("Felaktiga rader sparade i bad_data.log");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Kunde inte spara felloggen:");
                    Console.WriteLine(ex.Message);
                }
            }
        }
    }
}
