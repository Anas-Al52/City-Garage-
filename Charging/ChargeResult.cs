namespace Stadsgaraget.Charging;

/// <summary>
/// Resultatet av en laddning: nivå före och efter, antal laddtimmar och kostnad.
/// En record är oföränderlig, så värdena kan inte ändras i efterhand.
/// </summary>
public record ChargeResult(int LevelBefore, int LevelAfter, int ChargingHours, int Cost);
