using System;

namespace Task3
{
    class Circle : IShape
    {
        public double Radius;

        public Circle(double radius)
        {
            Radius = radius;
        }

        public string GetName()
        {
            return "Circle";
        }

        public double GetArea()
        {
            return Math.PI * Radius * Radius;
        }
    }
}
