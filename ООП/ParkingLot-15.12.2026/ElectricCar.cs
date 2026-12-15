using System;

namespace ParkingLot
{
    // Наследява Car и едновременно имплементира интерфейса IElectric
    public class ElectricCar : Car, IElectric
    {
        private int batteryPercent;
        private bool wasCharged;

        public ElectricCar(string plate, string owner, int batteryPercent)
            : base(plate, owner)
        {
            BatteryPercent = batteryPercent;
        }

        public int BatteryPercent
        {
            get { return batteryPercent; }
            private set
            {
                if (value < 0 || value > 100)
                {
                    throw new ArgumentException("Батерията трябва да е между 0 и 100%.");
                }
                batteryPercent = value;
            }
        }

        public void Charge()
        {
            if (BatteryPercent == 100)
            {
                throw new InvalidOperationException("Батерията вече е пълна.");
            }
            BatteryPercent = 100;
            wasCharged = true;
        }

        // Паркингът е с 50% отстъпка, но зареждането струва 10 лв.
        public override decimal CalculateFee(int hours)
        {
            decimal fee = base.CalculateFee(hours) / 2;
            if (wasCharged)
            {
                fee += 10m;
            }
            return fee;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + ", батерия: " + BatteryPercent + "%";
        }
    }
}
