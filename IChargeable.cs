namespace SmartFleetManagement
{
    public interface IChargeable
    {
        void ChargeBattery();
        double BatteryLevel { get; }
    }
}