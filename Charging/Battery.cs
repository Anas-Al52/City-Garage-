namespace Stadsgaraget.Charging;

/// <summary>
/// Ett batteri som laddas 20 procentenheter per timme, aldrig över 100 %.
/// Laddningen kostar 5 kr per timme som batteriet faktiskt laddas.
/// Logiken ligger här (inte i ElectricCar) så att nya laddbara fordon kan
/// återanvända den utan att koden upprepas.
/// </summary>
public class Battery
{
    public const int MinLevel = 0;
    public const int MaxLevel = 100;
    private const int PercentPerHour = 20;
    private const int CostPerChargingHour = 5;

    public Battery(int level)
    {
        if (level < MinLevel || level > MaxLevel)
        {
            throw new ArgumentOutOfRangeException(nameof(level), $"Laddnivån måste vara {MinLevel}–{MaxLevel} %.");
        }

        Level = level;
    }

    public int Level { get; private set; }

    public ChargeResult Charge(int hours)
    {
        int levelBefore = Level;
        int chargingHours = 0;

        // Ladda en timme i taget så länge fordonet står kvar och batteriet inte är fullt.
        while (chargingHours < hours && Level < MaxLevel)
        {
            Level = Math.Min(MaxLevel, Level + PercentPerHour);
            chargingHours++;
        }

        return new ChargeResult(levelBefore, Level, chargingHours, chargingHours * CostPerChargingHour);
    }
}
