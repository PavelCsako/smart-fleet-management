using System;
using System.Text.Json.Serialization;

namespace SmartFleetManagement
{
    [JsonDerivedType(typeof(ElectricCar), typeDiscriminator: "Electric")]
    [JsonDerivedType(typeof(CombustionCar), typeDiscriminator: "Combustion")]
    public abstract class Vehicle
    {
        public string LicensePlate { get; private set; }
        public string Model { get; private set; }
        public double Mileage { get; protected set; }
        public bool IsAvailable { get; private set; }

        protected Vehicle(string licensePlate, string model, double mileage)
        {
            LicensePlate = licensePlate;
            Model = model;
            Mileage = mileage;
            IsAvailable = true; 
        }

        public void Rent()
        {
            if (!IsAvailable) 
            {
                Console.WriteLine($"\nEroare: {Model} ({LicensePlate}) este deja inchiriata!");
                return;
            }
            IsAvailable = false;
            Console.WriteLine($"\nSucces: Ai inchiriat {Model} ({LicensePlate})!");
        }

        public void ReturnVehicle(double distanceDriven)
        {
            IsAvailable = true;
            Mileage += distanceDriven;
            Console.WriteLine($"\nSucces: {Model} a fost returnata. Ai parcurs {distanceDriven} km. Total km: {Mileage}.");
        }

        public abstract void DisplayInfo();
    }
}