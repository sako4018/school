class Cars
{
    public string Model { get; private set; }
    public string Type_Of_Engine { get; private set; }
    public string Tuning { get; private set; }
    public int Wheels { get; private set; }

    public Cars(string model, string type_of_engine, string tuning, int wheels)
    {
        if (wheels <= 0)
        {
            throw new ArgumentException("Wheels must be positive.");
        }
        Model = model;
        Type_Of_Engine = type_of_engine;
        Tuning = tuning;
        Wheels = wheels;
    }
    public Cars(string model, string type_of_engine) : this(model, type_of_engine, "stock", 4)
    {
    }
    public Cars(string tuning)
    {
        Model = "Unknown";
        Type_Of_Engine = "Unknown";
        Tuning = tuning;
        Wheels = 4;
    }
    public Cars() : this("Unknown model", "Unknown type", "stock", 4)
    {
    }

    public void Print()
    {
        Console.WriteLine($"Model: {Model}, engine: {Type_Of_Engine}, tuning: {Tuning}, wheels: {Wheels}");
    }
}
