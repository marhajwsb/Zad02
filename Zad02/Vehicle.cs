class Vehicle
{
    public string Name { get; private set; } = string.Empty;
    public string Manufacturer { get; private set; } = string.Empty;
    public int Id { get; private set; }
    public double Mileage { get; private set; }
    public int Years { get; private set; }

    public virtual void Read()
    {
        Name = ReadNonEmptyString("Enter vehicle name: ");
        Manufacturer = ReadNonEmptyString("Enter manufacturer: ");
        Id = ReadPositiveInt("Enter vehicle ID: ");
        Mileage = ReadPositiveDouble("Enter mileage (km): ");
        Years = ReadPositiveInt("Enter number of years: ");
    }

    public virtual void Show()
    {
        Console.WriteLine($"Vehicle Name: {Name}");
        Console.WriteLine($"Manufacturer: {Manufacturer}");
        Console.WriteLine($"ID: {Id}");
        Console.WriteLine($"Mileage: {Mileage} km");
        Console.WriteLine($"Years: {Years}");
    }

    protected string ReadNonEmptyString(string message)
    {
        string input;
        do
        {
            Console.Write(message);
            input = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Invalid input. Please enter a non-empty value.");
            }
        } while (string.IsNullOrWhiteSpace(input));
        return input;
    }

    protected int ReadPositiveInt(string message)
    {
        int value;
        do
        {
            Console.Write(message);
            if (!int.TryParse(Console.ReadLine(), out value) || value < 0)
            {
                Console.WriteLine("Invalid value. Please enter a positive integer.");
            }
        } while (value < 0);
        return value;
    }

    protected double ReadPositiveDouble(string message)
    {
        double value;
        do
        {
            Console.Write(message);
            if (!double.TryParse(Console.ReadLine(), out value) || value < 0)
            {
                Console.WriteLine("Invalid value. Please enter a positive number.");
            }
        } while (value < 0);
        return value;
    }
}