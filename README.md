# FailSafeWeatherMonitor

Ett konsolbaserat väderprogram utvecklat som en del av min utbildning inom systemutveckling.

## Om projektet

FailSafeWeatherMonitor är ett program som kan importera historisk väderdata, hämta aktuell väderinformation och visa statistik över sparad data.

Programmet använder en SQL Server-databas för att lagra väderinformationen. Projektet är utvecklat i C# med Entity Framework Core och använder Open-Meteo API för att hämta aktuell väderdata.

## Funktioner

Programmet innehåller följande funktioner:

- JSON-import: Importerar historisk väderdata från en JSON-fil.
- Datavalidering: Kontrollerar att importerad data har korrekt format och innehåll.
- Felhantering: Sparar felaktiga rader i en separat fellogg.
- API-hämtning: Hämtar aktuell väderdata från Open-Meteo API.
- Databaslagring: Sparar väderinformationen i SQL Server.
- Dubblettkontroll: Kontrollerar om väderdata redan finns i databasen.
- Statistik: Visar sparad väderdata och beräknar högsta, lägsta och genomsnittliga temperatur.

## Tekniker och verktyg

| Teknik | Användningsområde |
|---|---|
| C# | Programmeringsspråk |
| .NET 10 | Utvecklingsplattform |
| Entity Framework Core | Databashantering |
| SQL Server | Lagring av väderdata |
| LINQ | Filtrering och beräkningar |
| JSON | Import av historisk väderdata |
| Open-Meteo API | Hämtning av aktuell väderdata |
| Spectre.Console | Presentation av information i konsolen |
| Visual Studio | Utvecklingsmiljö |

## Projektstruktur

Projektet är uppdelat i olika mappar för att hålla koden organiserad och göra den enklare att arbeta med.

```
FailSafeWeatherMonitor/
│
├── Data/
│   ├── WeatherDbContext.cs
│   └── WeatherDbContextFactory.cs
│
├── Migrations/
│
├── Models/
│   └── WeatherDataPoint.cs
│
├── Services/
│   ├── JsonImportService.cs
│   ├── WeatherApiService.cs
│   └── WeatherStatisticsService.cs
│
├── Program.cs
├── appsettings.json
└── weatherdata.json
```

## Databas

Databasen hanteras med Entity Framework Core och Code First.

Databasens struktur utgår från programmets modeller. Med hjälp av migrationer kan databasen skapas och uppdateras när strukturen förändras.

## Väderdata

Programmet använder två olika datakällor:

Historisk väderdata

Läses in från filen weatherdata.json. Informationen kontrolleras innan den sparas i databasen.

Aktuell väderdata

Hämtas från Open-Meteo API och sparas sedan i SQL Server.

Programmet kontrollerar även om informationen redan finns i databasen för att undvika dubbletter.

## Felloggning

Felaktiga rader från weatherdata.json sparas i bad_data.log. Filen hamnar i mappen bin/Debug/net10.0/ och skrivs över vid varje import.

## Starta programmet

För att köra projektet behöver du:

- Visual Studio
- .NET 10 SDK
- SQL Server

När programmet startas första gången behöver databasen skapas. Anslutningssträngen i appsettings.json använder (localdb)\MSSQLLocalDB. Skapa databasen med följande kommando:

```
dotnet ef database update --project FailSafeWeatherMonitor
```

Därefter kan programmet startas från Visual Studio.

## Programmets meny

När programmet startar visas följande meny:

```
1. Importera historisk väderdata
2. Hämta aktuell väderdata
3. Visa väderstatistik
4. Avsluta
```

## Vad jag har lärt mig

Genom projektet har jag fått praktisk erfarenhet av att arbeta med C#, databaser och olika datakällor.

Jag har bland annat arbetat med:

- Import och validering av JSON-data.
- API-anrop och hämtning av extern information.
- SQL Server och Entity Framework Core.
- Felhantering och kontroll av dubbletter.
- Uppdelning av kod i separata klasser och tjänster.

Projektet har gett mig en bättre förståelse för hur man bygger upp ett konsolprogram och hur olika delar kan samarbeta för att skapa en fungerande applikation.
