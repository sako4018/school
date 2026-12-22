namespace ParkingLot
{
    public class Car : Vehicle
    {
        public Car(string plate, string owner)
            : base(plate, owner)
        {
        }

        public override VehicleSize Size
        {
            get { return VehicleSize.Medium; }
        }

        public override decimal CalculateFee(int hours)
        {
            return hours * 2m;
        }
    }
}
