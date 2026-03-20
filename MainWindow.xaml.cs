using System;
using System.Windows;

namespace SmartFleetManagement
{
    public partial class MainWindow : Window
    {
        private FleetManager _fleet;

        public MainWindow()
        {
            InitializeComponent();
            _fleet = new FleetManager();
            _fleet.LoadData();
            RefreshList(); 
        }

        private void RefreshList()
        {
            LstVehicles.Items.Clear();
            foreach (var v in _fleet.GetAvailableVehicles())
            {
                string type = v is ElectricCar ? "⚡ EV" : "⛽ Combustie";
                LstVehicles.Items.Add($"[{type}] {v.Model} ({v.LicensePlate}) | KM: {v.Mileage}");
            }
        }

        private void BtnAddCar_Click(object sender, RoutedEventArgs e)
        {
            string model = TxtModel.Text;
            string plate = TxtPlate.Text;

            if (string.IsNullOrWhiteSpace(model) || string.IsNullOrWhiteSpace(plate))
            {
                MessageBox.Show("Te rog completeaza modelul si numarul de inmatriculare!", "Eroare", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!double.TryParse(TxtMileage.Text, out double km) || km < 0) km = 0;

            if (RbElectric.IsChecked == true)
                _fleet.AddVehicle(new ElectricCar(plate, model, km));
            else
                _fleet.AddVehicle(new CombustionCar(plate, model, km));

            _fleet.SaveData();
            RefreshList();

            TxtModel.Clear(); TxtPlate.Clear(); TxtMileage.Clear();
            MessageBox.Show("Masina a fost adaugata cu succes!", "Succes", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnRent_Click(object sender, RoutedEventArgs e)
        {
            if (LstVehicles.SelectedItem == null)
            {
                MessageBox.Show("Te rog da click pe o masina din lista pentru a o inchiria!", "Atentie", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string selectedText = LstVehicles.SelectedItem.ToString() ?? "";
            int start = selectedText.IndexOf('(') + 1;
            int end = selectedText.IndexOf(')');
            string plate = selectedText.Substring(start, end - start);

            _fleet.RentVehicleByPlate(plate);
            _fleet.SaveData();
            RefreshList();
            MessageBox.Show($"Ai inchiriat masina {plate}.", "Succes", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnReturn_Click(object sender, RoutedEventArgs e)
        {
            string plate = TxtReturnPlate.Text;
            
            if (!_fleet.CanBeReturned(plate)) 
            {
                MessageBox.Show("Numar invalid sau masina este deja in parcare!", "Eroare", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!double.TryParse(TxtReturnKm.Text, out double km) || km < 0)
            {
                MessageBox.Show("Introdu un numar valid de km (pozitiv)!", "Eroare", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            _fleet.ReturnVehicleByPlate(plate, km);
            _fleet.SaveData();
            RefreshList();

            TxtReturnPlate.Text = "Nr. Auto..."; TxtReturnKm.Text = "Km Parcursi...";
            MessageBox.Show($"Masina {plate} a fost returnata cu succes!", "Succes", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}