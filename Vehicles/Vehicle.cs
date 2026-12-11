namespace Stadsgaraget.Vehicles;

/// <summary>
/// Abstrakt basklass för alla fordon. Varje subklass bestämmer själv sitt timpris,
/// så koden som räknar ut priset behöver aldrig veta vilken typ av fordon det är.
/// </summary>
public abstract class Vehicle
{
    protected Vehicle(string registrationNumber, DateTime parkedAt)
    {
        RegistrationNumber = NormalizeRegistrationNumber(registrationNumber);
        ParkedAt = parkedAt;
    }

    // Endast get: registreringsnummer och ankomsttid kan inte ändras efter att fordonet skapats.
    public string RegistrationNumber { get; }

    public DateTime ParkedAt { get; }

    public abstract string TypeName { get; }

    public abstract int PricePerHour();

    public int CalculateParkingPrice(int hours) => hours * PricePerHour();

    public override string ToString() => $"{TypeName} {RegistrationNumber}";

    /// <summary>
    /// "abc123", " ABC 123 " och "ABC123" räknas som samma fordon.
    /// </summary>
    public static string NormalizeRegistrationNumber(string text) =>
        string.Concat(text.Where(c => !char.IsWhiteSpace(c))).ToUpperInvariant();
}
