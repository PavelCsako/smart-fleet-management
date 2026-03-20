namespace SmartFleetManagement
{
    public interface IRefuelable
    {
        void Refuel();
        double FuelLevel { get; }
    }
}