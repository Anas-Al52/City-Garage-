namespace Stadsgaraget.Charging;

/// <summary>
/// Allt som kan laddas i garaget. Garaget frågar bara "kan fordonet laddas?",
/// aldrig "är det en elbil?". En ny laddbar fordonstyp behöver bara implementera
/// detta interface – koden som hanterar laddning behöver inte ändras.
/// </summary>
public interface IChargeable
{
    int BatteryLevel { get; }

    ChargeResult Charge(int hours);
}
