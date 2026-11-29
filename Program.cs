
using FailSafeWeatherMonitor.Data;
using FailSafeWeatherMonitor.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Spectre.Console;
using System.IO;

Console.WriteLine("1. Programmet startar");

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json")
    .Build();

Console.WriteLine("2. Inställningarna har lästs");

var connectionString = configuration.GetConnectionString("DefaultConnection");

Console.WriteLine("3. Anslutningssträngen har hämtats");

var options = new DbContextOptionsBuilder<WeatherDbContext>()
    .UseSqlServer(connectionString)
    .Options;

Console.WriteLine("4. Databasinställningarna är skapade");

using var dbContext = new WeatherDbContext(options);

Console.WriteLine("5. DbContext har skapats");

Console.WriteLine("6. Testar databasanslutningen...");

try
{
    dbContext.Database.GetDbConnection().Open();

    Console.WriteLine("Databasanslutningen fungerar!");

    dbContext.Database.GetDbConnection().Close();
}
catch (Exception ex)
{
    Console.WriteLine("FEL VID DATABASANSLUTNING:");
    Console.WriteLine(ex.Message);
    return;
}

while (true)
{
    var val = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("[yellow]Välkommen till FailSafe WeatherMonitor![/]")
            .HighlightStyle(new Style(Color.Green))
            .AddChoices(
                "1. Importera historisk väderdata",
                "2. Hämta aktuell väderdata",
                "3. Visa väderstatistik",
                "4. Avsluta"
            ));

    switch (val)
    {
        case "1. Importera historisk väderdata":

            var importService = new JsonImportService(dbContext);

            string filsökväg = Path.Combine(
                AppContext.BaseDirectory,
                "weatherdata.json"
            );

            importService.ImporteraJson(filsökväg);

            break;

        case "2. Hämta aktuell väderdata":

            var apiService = new WeatherApiService(dbContext);

            apiService.HämtaAktuellVäderdata();

            break;

        case "3. Visa väderstatistik":

            var statistikService = new WeatherStatisticsService(dbContext);

            statistikService.VisaVäderstatistik();

            break;

        case "4. Avsluta":

            AnsiConsole.MarkupLine("[red]Programmet avslutas. Tack för idag![/]");

            return;
    }
}
