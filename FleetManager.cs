using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SmartFleetManagement
{
    public class FleetManager
    {
        private List<Vehicle> _vehicles;

        public FleetManager()
        {
            _vehicles = new List<Vehicle>();
        }

        public void AddVehicle(Vehicle v)
        {
            _vehicles.Add(v);
            Console.WriteLine($"Vehiculul {v.Model} ({v.LicensePlate}) a fost adaugat cu succes in sistem.");
        }

        public void ShowAvailableVehicles()
        {
            Console.WriteLine("\nMASINI DISPONIBILE IN SISTEM:");
            bool gasit = false;
            foreach (var v in _vehicles)
            {
                if (v.IsAvailable)
                {
                    v.DisplayInfo(); 
                    gasit = true;
                }
            }
            if (!gasit) Console.WriteLine("Nu exista masini disponibile momentan.\n");
        }

        public bool HasAvailableVehicles()
        {
            return _vehicles.Exists(v => v.IsAvailable);
        }

        public List<Vehicle> GetAvailableVehicles()
        {
            return _vehicles.FindAll(v => v.IsAvailable);
        }

        private Vehicle? FindVehicle(string licensePlate)
        {
            return _vehicles.Find(v => v.LicensePlate.Equals(licensePlate, StringComparison.OrdinalIgnoreCase));
        }

        public void RentVehicleByPlate(string licensePlate)
        {
            Vehicle? v = FindVehicle(licensePlate);
            if (v != null)
            {
                v.Rent();
            }
            else
            {
                Console.WriteLine("\nEroare: Nu am gasit nicio masina cu acest numar in sistem.");
            }
        }

        public bool CanBeReturned(string licensePlate)
        {
            Vehicle? v = FindVehicle(licensePlate);
            
            if (v == null)
            {
                Console.WriteLine("\n[Eroare] Nu am gasit nicio masina cu acest numar in sistem!");
                return false;
            }
            if (v.IsAvailable)
            {
                Console.WriteLine("\n[Eroare] Masina exista, dar este deja in parcare (nu a fost inchiriata)!");
                return false;
            }
            
            return true; 
        }

        public void ReturnVehicleByPlate(string licensePlate, double distance)
        {
            Vehicle? v = FindVehicle(licensePlate);
            if (v != null)
            {
                v.ReturnVehicle(distance);
            }
        }

        public void SaveData()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(_vehicles, options);
            File.WriteAllText("flota.json", jsonString);
        }

        public void LoadData()
        {
            if (File.Exists("flota.json"))
            {
                string jsonString = File.ReadAllText("flota.json");
                _vehicles = JsonSerializer.Deserialize<List<Vehicle>>(jsonString) ?? new List<Vehicle>();
            }
        }
    }
}