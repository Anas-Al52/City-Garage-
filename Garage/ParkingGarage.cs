using Stadsgaraget.Charging;
using Stadsgaraget.Vehicles;

namespace Stadsgaraget.Garage;

/// <summary>
/// Håller reda på vilka fordon som står var, garagets klocka och alla kvitton.
/// Klassen skriver ingenting till konsolen – det gör Menu.
/// </summary>
public class ParkingGarage
{
    public const int Capacity = 10;
    private const int MinimumBilledHours = 1;

    // Nyckel = platsnummer (1–10), värde = fordonet som står där. Lediga platser finns inte i listan.
    private readonly Dictionary<int, Vehicle> _parkedVehicles = new();
    private readonly List<Receipt> _receipts = new();

    public ParkingGarage(DateTime startTime)
    {
        Now = startTime;
    }

    // Klockan kan bara ändras inifrån klassen, via AdvanceOneHour.
    public DateTime Now { get; private set; }

    public IReadOnlyList<Receipt> Receipts => _receipts;

    public int OccupiedSpots => _parkedVehicles.Count;

    public int FreeSpots => Capacity - OccupiedSpots;

    public bool IsFull => FreeSpots == 0;

    public int TotalEarnings => _receipts.Sum(receipt => receipt.Total);

    public void AdvanceOneHour() => Now = Now.AddHours(1);

    public bool IsParked(string registrationNumber)
    {
        string normalized = Vehicle.NormalizeRegistrationNumber(registrationNumber);
        return _parkedVehicles.Values.Any(vehicle => vehicle.RegistrationNumber == normalized);
    }

    public Vehicle? GetVehicleAt(int spot) => _parkedVehicles.GetValueOrDefault(spot);

    /// <summary>
    /// Parkerar fordonet på den lediga plats som har lägst nummer och returnerar platsnumret.
    /// </summary>
    public int Park(Vehicle vehicle)
    {
        if (IsParked(vehicle.RegistrationNumber))
        {
            throw new InvalidOperationException($"{vehicle.RegistrationNumber} står redan i garaget.");
        }

        int spot = Enumerable.Range(1, Capacity).FirstOrDefault(number => !_parkedVehicles.ContainsKey(number));
        if (spot == 0)
        {
            throw new InvalidOperationException("Garaget är fullt.");
        }

        _parkedVehicles[spot] = vehicle;
        return spot;
    }

    /// <summary>
    /// Hämtar ut fordonet, skapar ett kvitto och sparar det. Returnerar null om fordonet inte finns.
    /// </summary>
    public Receipt? CheckOut(string registrationNumber)
    {
        string normalized = Vehicle.NormalizeRegistrationNumber(registrationNumber);
        int spot = _parkedVehicles
            .Where(pair => pair.Value.RegistrationNumber == normalized)
            .Select(pair => pair.Key)
            .FirstOrDefault();

        if (spot == 0)
        {
            return null;
        }

        Vehicle vehicle = _parkedVehicles[spot];
        int hoursParked = (int)(Now - vehicle.ParkedAt).TotalHours;
        int billedHours = Math.Max(MinimumBilledHours, hoursParked);

        // Garaget frågar bara om fordonet KAN laddas – inte vilken typ det är.
        ChargeResult? charge = vehicle is IChargeable chargeable
            ? chargeable.Charge(hoursParked)
            : null;

        var receipt = new Receipt(vehicle, spot, Now, billedHours, charge);
        _parkedVehicles.Remove(spot);
        _receipts.Add(receipt);
        return receipt;
    }
}
