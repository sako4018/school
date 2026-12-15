namespace ParkingLot
{
    public interface IElectric
    {
        int BatteryPercent { get; }

        void Charge();
    }
}
