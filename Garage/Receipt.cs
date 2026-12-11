using System.Text;
using Stadsgaraget.Charging;
using Stadsgaraget.Vehicles;

namespace Stadsgaraget.Garage;

/// <summary>
/// Ett kvitto när ett fordon hämtas ut. Alla värden sätts i konstruktorn och kan inte ändras.
/// </summary>
public class Receipt
{
    public Receipt(Vehicle vehicle, int spot, DateTime timeOut, int hours, ChargeResult? charge)
    {
        VehicleDescription = vehicle.ToString();
        Spot = spot;
        TimeIn = vehicle.ParkedAt;
        TimeOut = timeOut;
        Hours = hours;
        ParkingCost = vehicle.CalculateParkingPrice(hours);
        Charge = charge;
    }

    public string VehicleDescription { get; }

    public int Spot { get; }

    public DateTime TimeIn { get; }

    public DateTime TimeOut { get; }

    public int Hours { get; }

    public int ParkingCost { get; }

    // null om fordonet inte kan laddas.
    public ChargeResult? Charge { get; }

    public int Total => ParkingCost + (Charge?.Cost ?? 0);

    public override string ToString()
    {
        var text = new StringBuilder();
        text.AppendLine("--- Kvitto ---");
        text.AppendLine($"{VehicleDescription}, plats {Spot}");
        text.AppendLine($"In {TimeIn:HH:mm}, ut {TimeOut:HH:mm}, {FormatHours(Hours)}");
        text.AppendLine($"Parkering: {ParkingCost} kr");

        if (Charge is not null)
        {
            text.AppendLine($"Laddnivå: {Charge.LevelBefore} % -> {Charge.LevelAfter} %");
            text.AppendLine($"Laddning: {FormatHours(Charge.ChargingHours)}, {Charge.Cost} kr");
        }

        text.Append($"Att betala: {Total} kr");
        return text.ToString();
    }

    private static string FormatHours(int hours) => hours == 1 ? "1 timme" : $"{hours} timmar";
}
