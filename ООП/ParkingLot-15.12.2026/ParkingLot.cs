using System;
using System.Collections;
using System.Collections.Generic;

namespace ParkingLot
{
    // Generic паркинг: T може да е само Vehicle или негов наследник
    public class ParkingLot<T> : IEnumerable<T> where T : Vehicle
    {
        private T[] spots;
        private VehicleSize[] spotSizes;
        // Номер -> индекс на мястото, за бързо търсене по номер
        private Dictionary<string, int> plateToSpot;

        public ParkingLot(int smallSpots, int mediumSpots, int largeSpots)
        {
            if (smallSpots < 0 || mediumSpots < 0 || largeSpots < 0)
            {
                throw new ArgumentException("Броят места не може да е отрицателен.");
            }

            int total = smallSpots + mediumSpots + largeSpots;
            spots = new T[total];
            spotSizes = new VehicleSize[total];
            plateToSpot = new Dictionary<string, int>();

            // Първо малките места, после средните, накрая големите
            for (int i = 0; i < total; i++)
            {
                if (i < smallSpots)
                {
                    spotSizes[i] = VehicleSize.Small;
                }
                else if (i < smallSpots + mediumSpots)
                {
                    spotSizes[i] = VehicleSize.Medium;
                }
                else
                {
                    spotSizes[i] = VehicleSize.Large;
                }
            }
        }

        public decimal Income { get; private set; }

        public int Capacity
        {
            get { return spots.Length; }
        }

        public int FreeSpots
        {
            get { return spots.Length - plateToSpot.Count; }
        }

        // Индексатор: parking[5] връща превозното средство на място 5 (или null)
        public T this[int number]
        {
            get
            {
                CheckSpotNumber(number);
                return spots[number - 1];
            }
        }

        public VehicleSize GetSpotSize(int number)
        {
            CheckSpotNumber(number);
            return spotSizes[number - 1];
        }

        // Връща номера на мястото, на което е паркирано
        public int Park(T vehicle)
        {
            if (plateToSpot.ContainsKey(vehicle.Plate))
            {
                throw new InvalidOperationException("Кола с номер " + vehicle.Plate + " вече е в паркинга.");
            }

            for (int i = 0; i < spots.Length; i++)
            {
                // Може да паркира на място със същия или по-голям размер
                if (spots[i] == null && spotSizes[i] >= vehicle.Size)
                {
                    spots[i] = vehicle;
                    plateToSpot.Add(vehicle.Plate, i);
                    return i + 1;
                }
            }

            throw new InvalidOperationException("Няма свободно място за размер " + vehicle.Size + ".");
        }

        // Изкарва колата и връща колко трябва да плати
        public decimal Leave(string plate, int hours)
        {
            if (hours <= 0)
            {
                throw new ArgumentException("Часовете трябва да са поне 1.");
            }

            T vehicle = Find(plate);
            int index = plateToSpot[vehicle.Plate];

            decimal fee = vehicle.CalculateFee(hours);
            Income += fee;

            spots[index] = null;
            plateToSpot.Remove(vehicle.Plate);
            return fee;
        }

        public T Find(string plate)
        {
            string key = plate.ToUpper();
            if (!plateToSpot.ContainsKey(key))
            {
                throw new KeyNotFoundException("Няма кола с номер " + key + " в паркинга.");
            }
            return spots[plateToSpot[key]];
        }

        public int GetSpotNumber(string plate)
        {
            Find(plate);
            return plateToSpot[plate.ToUpper()] + 1;
        }

        // Итератор: foreach минава само през заетите места
        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < spots.Length; i++)
            {
                if (spots[i] != null)
                {
                    yield return spots[i];
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private void CheckSpotNumber(int number)
        {
            if (number < 1 || number > spots.Length)
            {
                throw new IndexOutOfRangeException("Мястото трябва да е между 1 и " + spots.Length + ".");
            }
        }
    }
}
