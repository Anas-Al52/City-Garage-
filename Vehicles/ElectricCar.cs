using Stadsgaraget.Charging;

namespace Stadsgaraget.Vehicles;

/// <summary>
/// En elbil ÄR en bil (ärver parkeringspriset från Car) och KAN laddas (IChargeable).
/// Arvshierarkin har därmed två nivåer: Vehicle -> Car -> ElectricCar.
/// </summary>
public class ElectricCar : Car, IChargeable
{
    private readonly Battery _battery;

    public ElectricCar(string registrationNumber, DateTime parkedAt, int batteryLevel)
        : base(registrationNumber, parkedAt)
    {
        _battery = new Battery(batteryLevel);
    }

    public override string TypeName => "Elbil";

    public int BatteryLevel => _battery.Level;

    public ChargeResult Charge(int hours) => _battery.Charge(hours);
}
