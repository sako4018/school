namespace Task3
{
    class Rectangle : IShape
    {
        public double Width;
        public double Height;

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public string GetName()
        {
            return "Rectangle";
        }

        public double GetArea()
        {
            return Width * Height;
        }
    }
}
