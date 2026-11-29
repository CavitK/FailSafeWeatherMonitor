#FailSafe WeatherMonitor

Om projektet

FailSafe WeatherMonitor är ett konsolprogram som jag har utvecklat som en del av min utbildning inom systemutveckling.

Syftet med projektet är att kunna hämta, importera och visa väderdata från olika datakällor. Programmet använder en SQL Server-databas för att spara väderinformationen så att den kan användas senare.

Under arbetet har jag fått använda bland annat C#, Entity Framework Core, SQL Server och ett externt väder-API.

Funktioner

Programmet har följande funktioner:

Importera historisk väderdata från en JSON-fil.

Kontrollera och validera importerad data.

Hantera felaktiga rader och spara dem i en separat fellogg.

Hämta aktuell väderdata från Open-Meteo API.

Spara väderdata i en SQL Server-databas.

Kontrollera så att samma väderdata inte sparas flera gånger.

Visa sparad väderdata i en tabell.

Beräkna högsta, lägsta och genomsnittliga temperatur.

Tekniker och verktyg

Följande tekniker har använts i projektet:

C#

.NET 10

Entity Framework Core

SQL Server

LINQ

JSON

Open-Meteo API

Spectre.Console

Visual Studio

Projektstruktur

Projektet är uppdelat i olika mappar för att hålla koden organiserad.

Data – Innehåller databasanslutning och DbContext.

Models – Innehåller modellen för väderdata.

Migrations – Innehåller databasens migrationer.

Services – Innehåller funktionerna för JSON-import, API-hämtning och statistik.

Databas

Databasen hanteras med Entity Framework Core och Code First.

Det innebär att databasens struktur skapas utifrån programmets modeller. Migrationer används för att skapa och uppdatera databasen.

Väderdata

Den historiska väderinformationen läses in från en JSON-fil.

För aktuell väderdata används Open-Meteo API. Informationen hämtas och sparas sedan i databasen.

Programmet kontrollerar även om väderdata redan finns i databasen för att undvika dubbletter.

Starta programmet

För att köra projektet behöver du:

Visual Studio.

.NET 10 SDK.

SQL Server.

En korrekt anslutningssträng i appsettings.json.

När databasen är konfigurerad kan projektet startas från Visual Studio.

Meny

När programmet startar visas följande meny:

Importera historisk väderdata

Hämta aktuell väderdata

Visa väderstatistik

Avsluta

Vad jag har lärt mig

Genom projektet har jag fått mer erfarenhet av att arbeta med C# och databaser. Jag har bland annat fått arbeta med JSON-import, API-anrop, felhantering och Entity Framework Core.

Jag har också fått en bättre förståelse för hur olika delar av ett program kan delas upp i separata klasser och tjänster.

Projektet har varit ett bra sätt att få praktisk erfarenhet av att bygga ett program från grunden.
