namespace Stadsgaraget.Vehicles;

public class Motorcycle : Vehicle
{
    private const int HourlyRate = 10;

    public Motorcycle(string registrationNumber, DateTime parkedAt)
        : base(registrationNumber, parkedAt)
    {
    }

    public override string TypeName => "Motorcykel";

    public override int PricePerHour() => HourlyRate;
}
