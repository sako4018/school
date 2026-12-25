using System;
using System.Collections.Generic;

namespace Task3
{
    class Program
    {
        static void Main(string[] args)
        {
            List<IShape> shapes = new List<IShape>();
            shapes.Add(new Rectangle(4, 5));
            shapes.Add(new Circle(3));
            shapes.Add(new Rectangle(2, 3));

            IShape largest = shapes[0];

            foreach (IShape shape in shapes)
            {
                Console.WriteLine(shape.GetName() + ": " + Math.Round(shape.GetArea(), 2));

                if (shape.GetArea() > largest.GetArea())
                {
                    largest = shape;
                }
            }

            Console.WriteLine("Largest: " + largest.GetName() + " " + Math.Round(largest.GetArea(), 2));
        }
    }
}
