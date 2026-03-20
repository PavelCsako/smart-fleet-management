using System;

namespace SmartFleetManagement
{
    public class CombustionCar : Vehicle, IRefuelable
    {
        public double FuelLevel { get; private set; }

        public CombustionCar(string licensePlate, string model, double mileage) : base(licensePlate, model, mileage)
        {
            FuelLevel = 100.0;
        }

        public void Refuel()
        {
            FuelLevel = 100.0;
            Console.WriteLine($"{Model} a fost alimentata la 100%.");
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Cu combustibil: {Model} | Numar: {LicensePlate} | Rezervor: {FuelLevel}% | KM: {Mileage} | Disponibil: {IsAvailable}");
        }
    }
}