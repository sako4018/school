using System;
using System.Collections.Generic;

namespace Fragrance
{
    interface IFragrance
    {
        string GetAroma();
        int GetLongevity();
    }

    abstract class Perfume
    {
        public string Brand { get; private set; }
        public string Name { get; private set; }
        public double Price { get; private set; }

        protected Perfume(string brand, string name, double price)
        {
            if (string.IsNullOrWhiteSpace(brand) || string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Brand and name can not be empty.");
            }
            if (price < 0 || double.IsNaN(price) || double.IsInfinity(price))
            {
                throw new ArgumentException("Price can not be negative.");
            }
            Brand = brand;
            Name = name;
            Price = price;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Brand: {Brand}, Name: {Name}, Price: {Price:F2}");
        }

        public abstract string GetCategory();
    }

    class EauDeParfum : Perfume, IFragrance
    {
        private int oilPercentage;
        private string aroma;
        private int longevity;

        public int OilPercentage
        {
            get { return oilPercentage; }
            set
            {
                if (value < 0 || value > 100)
                {
                    throw new ArgumentException("Oil percentage must be from 0 to 100.");
                }
                oilPercentage = value;
            }
        }

        public EauDeParfum(string brand, string name, double price, int oilPercentage, string aroma, int longevity)
            : base(brand, name, price)
        {
            if (longevity < 1 || longevity > 24)
            {
                throw new ArgumentException("Time must be from 1 to 24 hours.");
            }
            OilPercentage = oilPercentage;
            this.aroma = aroma;
            this.longevity = longevity;
        }

        public override string GetCategory()
        {
            if (OilPercentage < 15)
            {
                return "Light";
            }
            else if (OilPercentage <= 20)
            {
                return "Medium";
            }
            else
            {
                return "Intense";
            }
        }

        public string GetAroma()
        {
            return aroma;
        }

        public int GetLongevity()
        {
            return longevity;
        }
    }

    class EauDeToilette : Perfume, IFragrance
    {
        public bool IsLimitedEdition { get; set; }
        private string aroma;
        private int longevity;

        public EauDeToilette(string brand, string name, double price, bool isLimitedEdition, string aroma, int longevity)
            : base(brand, name, price)
        {
            if (longevity < 1 || longevity > 24)
            {
                throw new ArgumentException("Time must be from 1 to 24 hours.");
            }
            IsLimitedEdition = isLimitedEdition;
            this.aroma = aroma;
            this.longevity = longevity;
        }

        public override string GetCategory()
        {
            if (IsLimitedEdition)
            {
                return "Limited edition";
            }
            return "Standard";
        }

        public string GetAroma()
        {
            return aroma;
        }

        public int GetLongevity()
        {
            return longevity;
        }
    }

    class PerfumeTester : IFragrance
    {
        public Guid Id { get; private set; }
        public string Notes { get; private set; }
        private int longevity;

        public PerfumeTester(string notes, int longevity)
        {
            if (longevity < 1 || longevity > 3)
            {
                throw new ArgumentException("Tester time must be from 1 to 3 hours.");
            }
            Id = Guid.NewGuid();
            Notes = notes;
            this.longevity = longevity;
        }

        public string GetAroma()
        {
            return Notes;
        }

        public int GetLongevity()
        {
            return longevity;
        }

        public void PrintTesterInfo()
        {
            Console.WriteLine($"Tester Id: {Id}, Notes: {Notes}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<IFragrance> fragrances = new List<IFragrance>();
            fragrances.Add(new EauDeParfum("Dior", "Sauvage", 180.00, 22, "Bergamot and amber", 12));
            fragrances.Add(new EauDeParfum("Chanel", "Bleu", 150.50, 15, "Citrus and wood notes", 9));
            fragrances.Add(new EauDeToilette("Versace", "Eros", 95.00, false, "Mint and vanilla", 8));
            fragrances.Add(new EauDeToilette("Hugo Boss", "Bottled", 80.00, true, "Apple and cinnamon", 10));
            fragrances.Add(new PerfumeTester("Fresh citrus", 2));

            Console.WriteLine("=== All fragrances ===");
            foreach (IFragrance fragrance in fragrances)
            {
                Console.WriteLine(fragrance.GetAroma());
                Console.WriteLine(fragrance.GetLongevity());
                if (fragrance is Perfume)
                {
                    Perfume perfume = (Perfume)fragrance;
                    perfume.PrintInfo();
                    Console.WriteLine(perfume.GetCategory());
                }
                if (fragrance is PerfumeTester)
                {
                    PerfumeTester tester = (PerfumeTester)fragrance;
                    tester.PrintTesterInfo();
                }
                Console.WriteLine();
            }

            List<IFragrance> sorted = new List<IFragrance>(fragrances);
            for (int i = 0; i < sorted.Count - 1; i++)
            {
                for (int j = 0; j < sorted.Count - 1 - i; j++)
                {
                    if (sorted[j].GetLongevity() > sorted[j + 1].GetLongevity())
                    {
                        IFragrance temp = sorted[j];
                        sorted[j] = sorted[j + 1];
                        sorted[j + 1] = temp;
                    }
                }
            }
            Console.WriteLine("=== Sorted by longevity ===");
            for (int i = 0; i < sorted.Count; i++)
            {
                Console.WriteLine(sorted[i].GetLongevity() + " h - " + sorted[i].GetAroma());
            }
            Console.WriteLine();

            Console.WriteLine("=== Longevity over 10 hours ===");
            int longCount = 0;
            for (int i = 0; i < fragrances.Count; i++)
            {
                if (fragrances[i].GetLongevity() > 10)
                {
                    Console.WriteLine(fragrances[i].GetLongevity() + " h - " + fragrances[i].GetAroma());
                    longCount++;
                }
            }
            if (longCount == 0)
            {
                Console.WriteLine("No data");
            }
            Console.WriteLine();

            double sum = 0;
            int parfumCount = 0;
            for (int i = 0; i < fragrances.Count; i++)
            {
                if (fragrances[i] is EauDeParfum)
                {
                    EauDeParfum edp = (EauDeParfum)fragrances[i];
                    sum = sum + edp.Price;
                    parfumCount++;
                }
            }
            Console.WriteLine("=== Average price of EauDeParfum ===");
            if (parfumCount == 0)
            {
                Console.WriteLine("No data");
            }
            else
            {
                Console.WriteLine((sum / parfumCount).ToString("F2"));
            }
            Console.WriteLine();

            int maxOil = -1;
            for (int i = 0; i < fragrances.Count; i++)
            {
                if (fragrances[i] is EauDeParfum)
                {
                    EauDeParfum edp = (EauDeParfum)fragrances[i];
                    if (edp.OilPercentage > maxOil)
                    {
                        maxOil = edp.OilPercentage;
                    }
                }
            }
            Console.WriteLine("=== Highest OilPercentage ===");
            if (maxOil == -1)
            {
                Console.WriteLine("No data");
            }
            else
            {
                for (int i = 0; i < fragrances.Count; i++)
                {
                    if (fragrances[i] is EauDeParfum)
                    {
                        EauDeParfum edp = (EauDeParfum)fragrances[i];
                        if (edp.OilPercentage == maxOil)
                        {
                            Console.WriteLine(edp.Brand + " " + edp.Name + " - " + maxOil + "%");
                        }
                    }
                }
            }
            Console.WriteLine();

            Console.WriteLine("=== Category check ===");
            int[] percents = { 14, 15, 20, 21 };
            for (int i = 0; i < percents.Length; i++)
            {
                EauDeParfum test = new EauDeParfum("Test", "Test", 1, percents[i], "test", 5);
                Console.WriteLine(percents[i] + "% -> " + test.GetCategory());
            }
        }
    }
}
