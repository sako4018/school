using System;

namespace ParkingLot
{
    public class Truck : Vehicle
    {
        private double loadTons;

        public Truck(string plate, string owner, double loadTons)
            : base(plate, owner)
        {
            LoadTons = loadTons;
        }

        public double LoadTons
        {
            get { return loadTons; }
            private set
            {
                if (value < 0 || value > 40)
                {
                    throw new ArgumentException("Товарът трябва да е между 0 и 40 тона.");
                }
                loadTons = value;
            }
        }

        public override VehicleSize Size
        {
            get { return VehicleSize.Large; }
        }

        // 5 лв. на час + 1 лв. на всеки тон товар
        public override decimal CalculateFee(int hours)
        {
            return hours * 5m + (decimal)LoadTons;
        }

        // Допълваме общата информация от базовия клас
        public override string GetInfo()
        {
            return base.GetInfo() + ", товар: " + LoadTons + " т";
        }
    }
}
