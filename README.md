# Stadsgaraget

Konsolprogram i C# (.NET 8) för ett parkeringsgarage med 10 platser.

Kör: öppna `Stadsgaraget.csproj` i Rider/Visual Studio, eller kör `dotnet run` i projektmappen.

## Struktur

| Mapp / fil | Ansvar |
|---|---|
| `Program.cs` | Startar programmet |
| `Vehicles/Vehicle.cs` | Abstrakt basklass (registreringsnummer, ankomsttid, pris) |
| `Vehicles/Car.cs`, `Motorcycle.cs` | Subklasser som överskuggar `PricePerHour()` |
| `Vehicles/ElectricCar.cs` | Ärver från `Car` och implementerar `IChargeable` |
| `Charging/IChargeable.cs` | Interface för allt som kan laddas |
| `Charging/Battery.cs` | Laddlogiken (20 %/timme, max 100 %, 5 kr/timme) |
| `Charging/ChargeResult.cs` | Resultatet av en laddning |
| `Garage/ParkingGarage.cs` | Platser (`Dictionary`), kvitton (`List`), klocka |
| `Garage/Receipt.cs` | Kvitto |
| `UI/Menu.cs` | Menyn och utskrifter |
| `UI/ConsoleInput.cs` | Säker inläsning så att programmet inte kraschar |

## Tolkning av laddkostnaden

Laddningen kostar 5 kr per timme som batteriet **faktiskt laddas**. När batteriet når 100 % slutar
laddningen och kostnaden. Exempel: 60 % och 5 timmar → 2 laddtimmar (60 → 80 → 100), 10 kr.
