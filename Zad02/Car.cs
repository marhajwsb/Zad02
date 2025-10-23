using System;

class Car : Vehicle
{
    public string Engine { get; private set; } = string.Empty;
    public string Color { get; private set; } = string.Empty;

    public void Read1()
    {
        Read();
        Engine = ReadNonEmptyString("Enter engine type: ");
        Color = ReadNonEmptyString("Enter color: ");
    }

    public void Show1()
    {
        Show();
        Console.WriteLine($"Engine: {Engine}");
        Console.WriteLine($"Color: {Color}");
    }
}
