using System;
using System.Collections.Generic;
using System.Text;

namespace ParkingLot
{
    public class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            ParkingLot<Vehicle> parking = new ParkingLot<Vehicle>(2, 3, 1);

            while (true)
            {
                PrintMenu(parking);
                string choice = Console.ReadLine();
                if (choice == null || choice == "0")
                {
                    break;
                }

                try
                {
                    if (choice == "1")
                    {
                        ParkVehicle(parking);
                    }
                    else if (choice == "2")
                    {
                        LeaveVehicle(parking);
                    }
                    else if (choice == "3")
                    {
                        ShowAll(parking);
                    }
                    else if (choice == "4")
                    {
                        FindVehicle(parking);
                    }
                    else if (choice == "5")
                    {
                        ChargeVehicle(parking);
                    }
                    else if (choice == "6")
                    {
                        ShowSpot(parking);
                    }
                    else
                    {
                        Console.WriteLine("Невалиден избор.");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Грешка: въведи число.");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("Грешка: " + ex.Message);
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine("Грешка: " + ex.Message);
                }
                catch (KeyNotFoundException ex)
                {
                    Console.WriteLine("Грешка: " + ex.Message);
                }
                catch (IndexOutOfRangeException ex)
                {
                    Console.WriteLine("Грешка: " + ex.Message);
                }

                Console.WriteLine();
                Console.Write("Натисни Enter за продължаване...");
                Console.ReadLine();
                Console.Clear();
            }

            Console.WriteLine("Общ приход за деня: " + parking.Income + " €");
            Console.WriteLine("Създадени превозни средства: " + Vehicle.CreatedCount);
        }

        private static void PrintMenu(ParkingLot<Vehicle> parking)
        {
            Console.WriteLine("=== ПАРКИНГ (свободни: " + parking.FreeSpots + "/" + parking.Capacity + ") ===");
            Console.WriteLine("Празни места: Large " + parking.GetFreeSpots(VehicleSize.Large) + "/" + parking.GetTotalSpots(VehicleSize.Large)
                + ", Medium " + parking.GetFreeSpots(VehicleSize.Medium) + "/" + parking.GetTotalSpots(VehicleSize.Medium)
                + ", Small " + parking.GetFreeSpots(VehicleSize.Small) + "/" + parking.GetTotalSpots(VehicleSize.Small));
            Console.WriteLine("Могат да влязат: мотори " + parking.CanFit(VehicleSize.Small)
                + ", коли " + parking.CanFit(VehicleSize.Medium)
                + ", тирове " + parking.CanFit(VehicleSize.Large));
            Console.WriteLine("1. Паркирай");
            Console.WriteLine("2. Изкарай (сметка)");
            Console.WriteLine("3. Покажи всички");
            Console.WriteLine("4. Намери по номер");
            Console.WriteLine("5. Зареди електрическа кола");
            Console.WriteLine("6. Виж място по номер");
            Console.WriteLine("0. Изход");
            Console.Write("Избор: ");
        }

        private static string Ask(string text)
        {
            Console.Write(text);
            string answer = Console.ReadLine();
            if (answer == null)
            {
                return "";
            }
            return answer.Trim();
        }

        private static void ParkVehicle(ParkingLot<Vehicle> parking)
        {
            string type = Ask("Вид (1 - кола, 2 - мотор, 3 - камион, 4 - електрическа кола): ");
            string plate = Ask("Регистрационен номер: ");
            string owner = Ask("Собственик: ");

            Vehicle vehicle;
            if (type == "1")
            {
                vehicle = new Car(plate, owner);
            }
            else if (type == "2")
            {
                vehicle = new Motorcycle(plate, owner);
            }
            else if (type == "3")
            {
                double tons = double.Parse(Ask("Товар в тонове: "));
                vehicle = new Truck(plate, owner, tons);
            }
            else if (type == "4")
            {
                int battery = int.Parse(Ask("Батерия в %: "));
                vehicle = new ElectricCar(plate, owner, battery);
            }
            else
            {
                Console.WriteLine("Няма такъв вид.");
                return;
            }

            int spot = parking.Park(vehicle);
            Console.WriteLine(vehicle.Plate + " е паркирана на място " + spot + ".");
        }

        private static void LeaveVehicle(ParkingLot<Vehicle> parking)
        {
            string plate = Ask("Регистрационен номер: ");
            int hours = int.Parse(Ask("Колко часа е стояла: "));

            decimal fee = parking.Leave(plate, hours);
            Console.WriteLine("Сметка: " + fee + " € Довиждане!");
        }

        private static void ShowAll(ParkingLot<Vehicle> parking)
        {
            int count = 0;
            foreach (Vehicle vehicle in parking)
            {
                Console.WriteLine("Място " + parking.GetSpotNumber(vehicle.Plate) + ": " + vehicle.GetInfo());
                count++;
            }

            if (count == 0)
            {
                Console.WriteLine("Паркингът е празен.");
            }
        }

        private static void FindVehicle(ParkingLot<Vehicle> parking)
        {
            string plate = Ask("Регистрационен номер: ");
            Vehicle vehicle = parking.Find(plate);
            Console.WriteLine("Място " + parking.GetSpotNumber(plate) + ": " + vehicle.GetInfo());
        }

        private static void ChargeVehicle(ParkingLot<Vehicle> parking)
        {
            string plate = Ask("Регистрационен номер: ");
            Vehicle vehicle = parking.Find(plate);

            IElectric electric = vehicle as IElectric;
            if (electric == null)
            {
                Console.WriteLine(vehicle.Plate + " не е електрическа.");
                return;
            }

            electric.Charge();
            Console.WriteLine(vehicle.Plate + " е заредена до " + electric.BatteryPercent + "% (+10 € към сметката).");
        }

        private static void ShowSpot(ParkingLot<Vehicle> parking)
        {
            int number = int.Parse(Ask("Номер на място (1-" + parking.Capacity + "): "));

            Vehicle vehicle = parking[number];
            string size = parking.GetSpotSize(number).ToString();

            if (vehicle == null)
            {
                Console.WriteLine("Място " + number + " (" + size + ") е свободно.");
            }
            else
            {
                Console.WriteLine("Място " + number + " (" + size + "): " + vehicle.GetInfo());
            }
        }
    }
}
