class Rectangle
{
    private double width;
    private double height;

    public Rectangle() : this(1, 1)
    {
    }

    public Rectangle(double width, double height)
    {
        if (width <= 0 || height <= 0)
        {
            throw new ArgumentException("Sides must be positive.");
        }
        this.width = width;
        this.height = height;
    }

    public double Area()
    {
        return width * height;
    }
}

class Circle
{
    private double radius;

    public Circle() : this(1)
    {
    }

    public Circle(double radius)
    {
        if (radius <= 0)
        {
            throw new ArgumentException("Radius must be positive.");
        }
        this.radius = radius;
    }

    public double Area()
    {
        return Math.PI * radius * radius;
    }
}
