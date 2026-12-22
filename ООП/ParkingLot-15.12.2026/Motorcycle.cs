namespace ParkingLot
{
    public class Motorcycle : Vehicle
    {
        public Motorcycle(string plate, string owner)
            : base(plate, owner)
        {
        }

        public override VehicleSize Size
        {
            get { return VehicleSize.Small; }
        }

        public override decimal CalculateFee(int hours)
        {
            return hours * 1m;
        }
    }
}
