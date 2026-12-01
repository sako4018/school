using System;
using System.Collections.Generic;

namespace Task_03_10
{
    interface IVehicle
    {
        void speedUp(int increment);
        void applyBrakes(int decrement);
    }

    class Bicycle : IVehicle
    {
        public int speed;
        public int gear;

        public Bicycle(int speed, int gear)
        {
            if (speed < 0)
            {
                throw new ArgumentException("Speed can not be negative.");
            }
            this.speed = speed;
            this.gear = gear;
        }

        public void speedUp(int increment)
        {
            if (increment < 0)
            {
                Console.WriteLine("Bicycle: negative change " + increment + " is rejected");
                return;
            }
            speed = speed + increment;
        }

        public void applyBrakes(int decrement)
        {
            if (decrement < 0)
            {
                Console.WriteLine("Bicycle: negative change " + decrement + " is rejected");
                return;
            }
            speed = speed - decrement;
            if (speed < 0)
            {
                speed = 0;
            }
        }

        public override string ToString()
        {
            return "Bicycle: speed = " + speed + ", gear = " + gear;
        }
    }

    class Car : IVehicle
    {
        public int speed;
        public int gear;

        public Car(int speed, int gear)
        {
            if (speed < 0)
            {
                throw new ArgumentException("Speed can not be negative.");
            }
            this.speed = speed;
            this.gear = gear;
        }

        public void speedUp(int increment)
        {
            if (increment < 0)
            {
                Console.WriteLine("Car: negative change " + increment + " is rejected");
                return;
            }
            speed = speed + increment;
        }

        public void applyBrakes(int decrement)
        {
            if (decrement < 0)
            {
                Console.WriteLine("Car: negative change " + decrement + " is rejected");
                return;
            }
            speed = speed - decrement;
            if (speed < 0)
            {
                speed = 0;
            }
        }

        public override string ToString()
        {
            return "Car: speed = " + speed + ", gear = " + gear;
        }
    }

    class Generic<T>
    {
        private List<T> list = new List<T>();

        public int Count
        {
            get { return list.Count; }
        }

        public void Add(T item)
        {
            list.Add(item);
        }

        public T this[int index]
        {
            get { return list[index]; }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Generic<IVehicle> vehicles = new Generic<IVehicle>();

            vehicles.Add(new Bicycle(10, 3));
            vehicles.Add(new Car(60, 4));
            vehicles.Add(new Bicycle(5, 1));

            Console.WriteLine("At the start:");
            for (int i = 0; i < vehicles.Count; i++)
            {
                Console.WriteLine(vehicles[i]);
            }
            Console.WriteLine();

            IVehicle first = vehicles[0];
            first.speedUp(5);
            Console.WriteLine("After speedUp(5): " + first);

            first.applyBrakes(20);
            Console.WriteLine("After applyBrakes(20): " + first);

            first.speedUp(0);
            Console.WriteLine("After speedUp(0): " + first);

            first.speedUp(-5);
            first.applyBrakes(-5);
            Console.WriteLine("After negative changes: " + first);
            Console.WriteLine();

            vehicles[1].speedUp(40);
            vehicles[1].applyBrakes(30);

            Console.WriteLine("At the end:");
            for (int i = 0; i < vehicles.Count; i++)
            {
                Console.WriteLine(vehicles[i]);
            }
            Console.WriteLine("Total vehicles: " + vehicles.Count);
        }
    }
}
