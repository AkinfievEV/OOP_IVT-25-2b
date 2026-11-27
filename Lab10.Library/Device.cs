namespace Lab10.Library;

// Класс не относится к Person, но реализует IInit.
public class Device : IInit
{
    public string Model { get; set; }
    public int Year { get; set; }

    public Device()
    {
        Model = "Не указана";
        Year = 2000;
    }

    public Device(string model, int year)
    {
        Model = string.IsNullOrWhiteSpace(model) ? "Не указана" : model;
        Year = year >= 1980 && year <= 2035 ? year : 2000;
    }

    public void Init()
    {
        Console.Write("Модель устройства: ");
        Model = Console.ReadLine() ?? "";

        Console.Write("Год выпуска: ");
        if (int.TryParse(Console.ReadLine(), out int year))
            Year = year;
    }

    public void RandomInit()
    {
        Model = $"Device-{Random.Shared.Next(100, 999)}";
        Year = Random.Shared.Next(2000, 2027);
    }

    public void Show()
    {
        Console.WriteLine($"Устройство: {Model}, год выпуска: {Year}");
    }
}
