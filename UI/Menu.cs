using Stadsgaraget.Charging;
using Stadsgaraget.Garage;
using Stadsgaraget.Vehicles;

namespace Stadsgaraget.UI;

/// <summary>
/// Sköter all kommunikation med användaren: visar menyn, läser in val och skriver ut resultat.
/// </summary>
public class Menu
{
    private const int ExitChoice = 0;
    private const int ParkChoice = 1;
    private const int CheckOutChoice = 2;
    private const int ShowGarageChoice = 3;
    private const int StatisticsChoice = 4;
    private const int AdvanceClockChoice = 5;

    private const int CarType = 1;
    private const int MotorcycleType = 2;
    private const int ElectricCarType = 3;

    private readonly ParkingGarage _garage;

    public Menu(ParkingGarage garage)
    {
        _garage = garage;
    }

    public void Run()
    {
        while (true)
        {
            PrintMenu();
            int choice = ConsoleInput.ReadInt("> ", ExitChoice, AdvanceClockChoice);
            Console.WriteLine();

            switch (choice)
            {
                case ParkChoice:
                    ParkVehicle();
                    break;
                case CheckOutChoice:
                    CheckOutVehicle();
                    break;
                case ShowGarageChoice:
                    ShowGarage();
                    break;
                case StatisticsChoice:
                    ShowStatistics();
                    break;
                case AdvanceClockChoice:
                    AdvanceClock();
                    break;
                case ExitChoice:
                    Console.WriteLine("Hej då!");
                    return;
            }

            Console.WriteLine();
        }
    }

    private void PrintMenu()
    {
        Console.WriteLine($"=== Stadsgaraget === Klockan är {_garage.Now:HH:mm}");
        Console.WriteLine("1. Parkera");
        Console.WriteLine("2. Hämta ut");
        Console.WriteLine("3. Visa garaget");
        Console.WriteLine("4. Statistik");
        Console.WriteLine("5. Spola fram en timme");
        Console.WriteLine("0. Avsluta");
    }

    private void ParkVehicle()
    {
        if (_garage.IsFull)
        {
            Console.WriteLine("Garaget är fullt. Inga lediga platser.");
            return;
        }

        string registrationNumber = ConsoleInput.ReadRegistrationNumber("Registreringsnummer: ");
        if (_garage.IsParked(registrationNumber))
        {
            Console.WriteLine($"{registrationNumber} står redan i garaget.");
            return;
        }

        Vehicle vehicle = CreateVehicle(registrationNumber);
        int spot = _garage.Park(vehicle);
        Console.WriteLine($"{vehicle.RegistrationNumber} står på plats {spot}.");
    }

    // Det enda stället i programmet där fordonstypen avgörs – här skapas fordonet.
    private Vehicle CreateVehicle(string registrationNumber)
    {
        int type = ConsoleInput.ReadInt(
            $"Typ ({CarType} = bil, {MotorcycleType} = motorcykel, {ElectricCarType} = elbil): ",
            CarType,
            ElectricCarType);

        return type switch
        {
            CarType => new Car(registrationNumber, _garage.Now),
            MotorcycleType => new Motorcycle(registrationNumber, _garage.Now),
            _ => new ElectricCar(
                registrationNumber,
                _garage.Now,
                ConsoleInput.ReadInt($"Laddnivå ({Battery.MinLevel}–{Battery.MaxLevel} %): ", Battery.MinLevel, Battery.MaxLevel)),
        };
    }

    private void CheckOutVehicle()
    {
        string registrationNumber = ConsoleInput.ReadRegistrationNumber("Registreringsnummer: ");
        Receipt? receipt = _garage.CheckOut(registrationNumber);

        if (receipt is null)
        {
            Console.WriteLine($"Det finns inget fordon med registreringsnummer {registrationNumber} i garaget.");
            return;
        }

        Console.WriteLine(receipt);
    }

    private void ShowGarage()
    {
        Console.WriteLine("--- Garaget ---");
        for (int spot = 1; spot <= ParkingGarage.Capacity; spot++)
        {
            Vehicle? vehicle = _garage.GetVehicleAt(spot);
            string status = vehicle is null
                ? "ledig"
                : $"{vehicle} (in {vehicle.ParkedAt:HH:mm})";

            Console.WriteLine($"Plats {spot,2}: {status}");
        }
    }

    private void ShowStatistics()
    {
        Console.WriteLine("--- Statistik ---");
        Console.WriteLine($"Lediga platser: {_garage.FreeSpots} av {ParkingGarage.Capacity}");
        Console.WriteLine($"Uthämtade fordon: {_garage.Receipts.Count}");
        Console.WriteLine($"Totalt intjänat: {_garage.TotalEarnings} kr");
    }

    private void AdvanceClock()
    {
        _garage.AdvanceOneHour();
        Console.WriteLine($"Klockan är nu {_garage.Now:HH:mm}.");
    }
}
