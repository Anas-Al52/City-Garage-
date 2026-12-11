using System.Text;
using Stadsgaraget.Garage;
using Stadsgaraget.UI;

// Program.cs startar bara programmet – all logik ligger i andra klasser.
Console.OutputEncoding = Encoding.UTF8;

var garage = new ParkingGarage(DateTime.Today.AddHours(9));
var menu = new Menu(garage);
menu.Run();
