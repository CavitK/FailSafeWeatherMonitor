
using Microsoft.EntityFrameworkCore;
using FailSafeWeatherMonitor.Data;
using Spectre.Console;

namespace FailSafeWeatherMonitor.Services
{
    public class WeatherStatisticsService
    {
        private readonly WeatherDbContext _dbContext;

        public WeatherStatisticsService(WeatherDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void VisaVäderstatistik()
        {
            var stationer = _dbContext.WeatherDataPoints
                .Select(w => w.StationName)
                .Distinct()
                .OrderBy(s => s)
                .ToList();

            if (stationer.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]Det finns ingen väderdata i databasen.[/]");
                return;
            }

            string valdStation = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[yellow]Välj en väderstation:[/]")
                    .AddChoices(stationer)
            );

            var mätningar = _dbContext.WeatherDataPoints
                .Where(w => w.StationName == valdStation)
                .OrderBy(w => w.Timestamp)
                .ToList();

            AnsiConsole.MarkupLine("");
            AnsiConsole.MarkupLine($"[green]Väderdata för {valdStation}[/]");

            var tabell = new Table();

            tabell.AddColumn("Datum");
            tabell.AddColumn("Temperatur");
            tabell.AddColumn("Luftfuktighet");
            tabell.AddColumn("Datakälla");

            foreach (var mätning in mätningar)
            {
                tabell.AddRow(
                    mätning.Timestamp.ToString("yyyy-MM-dd HH:mm"),
                    $"{mätning.Temperature:F1} °C",
                    $"{mätning.Humidity:F1} %",
                    mätning.DataSource
                );
            }

            AnsiConsole.Write(tabell);

            double högstaTemperatur = mätningar.Max(w => w.Temperature);
            double lägstaTemperatur = mätningar.Min(w => w.Temperature);
            double medelTemperatur = mätningar.Average(w => w.Temperature);

            AnsiConsole.MarkupLine("");
            AnsiConsole.MarkupLine("[yellow]Temperaturstatistik[/]");

            AnsiConsole.MarkupLine($"Högsta temperatur: {högstaTemperatur:F1} °C");
            AnsiConsole.MarkupLine($"Lägsta temperatur: {lägstaTemperatur:F1} °C");
            AnsiConsole.MarkupLine($"Medeltemperatur: {medelTemperatur:F1} °C");
        }
    }
}
