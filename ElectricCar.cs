using System;

namespace SmartFleetManagement
{
    public class ElectricCar : Vehicle, IChargeable
    {
        public double BatteryLevel { get; private set; }

        public ElectricCar(string licensePlate, string model, double mileage) : base(licensePlate, model, mileage)
        {
            BatteryLevel = 100.0;
        }

        public void ChargeBattery()
        {
            BatteryLevel = 100.0;
            Console.WriteLine($"{Model} a fost incarcata la 100%.");
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Electrica: {Model} | Numar: {LicensePlate} | Baterie: {BatteryLevel}% | KM: {Mileage} | Disponibil: {IsAvailable}");
        }
    }
}