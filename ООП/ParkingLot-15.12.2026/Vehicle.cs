using System;

namespace ParkingLot
{
    public abstract class Vehicle
    {
        private string plate;
        private string owner;

        // static - общ брояч за всички създадени превозни средства
        public static int CreatedCount { get; private set; }

        protected Vehicle(string plate, string owner)
        {
            Plate = plate;
            Owner = owner;
            CreatedCount++;
        }

        public string Plate
        {
            get { return plate; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 4 || value.Length > 10)
                {
                    throw new ArgumentException("Регистрационният номер трябва да е между 4 и 10 символа.");
                }
                plate = value.ToUpper();
            }
        }

        public string Owner
        {
            get { return owner; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Собственикът не може да е празен.");
                }
                owner = value;
            }
        }

        // Всеки наследник казва какъв е размерът му
        public abstract VehicleSize Size { get; }

        // Всеки наследник смята таксата по свой начин
        public abstract decimal CalculateFee(int hours);

        public virtual string GetInfo()
        {
            return GetType().Name + " " + Plate + " (собственик: " + Owner + ", размер: " + Size + ")";
        }
    }
}
