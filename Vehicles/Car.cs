namespace Stadsgaraget.Vehicles;

public class Car : Vehicle
{
    private const int HourlyRate = 25;

    public Car(string registrationNumber, DateTime parkedAt)
        : base(registrationNumber, parkedAt)
    {
    }

    public override string TypeName => "Bil";

    public override int PricePerHour() => HourlyRate;
}
