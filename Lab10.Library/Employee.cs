namespace Lab10.Library;

public class Employee : Person
{
    private int experience;
    private string position;

    public int Experience
    {
        get => experience;
        set => experience = value >= 0 && value <= 60 ? value : 0;
    }

    public string Position
    {
        get => position;
        set => position = string.IsNullOrWhiteSpace(value) ? "Не указана" : value.Trim();
    }

    public Employee() : base()
    {
        Experience = 0;
        Position = "Не указана";
    }

    public Employee(string name, int age, string gender, int experience, string position)
        : base(name, age, gender)
    {
        Experience = experience;
        Position = position;
    }

    public Employee(Employee other) : base(other)
    {
        Experience = other.Experience;
        Position = other.Position;
    }

    public override void Init()
    {
        base.Init();

        Console.Write("Стаж работы (лет): ");
        if (int.TryParse(Console.ReadLine(), out var enteredExperience))
            Experience = enteredExperience;

        Console.Write("Должность: ");
        Position = Console.ReadLine() ?? "";
    }

    public override void RandomInit()
    {
        base.RandomInit();
        Experience = Random.Shared.Next(0, 41);
        Position = "Сотрудник";
    }

    public override void Show()
    {
        Console.WriteLine($"Сотрудник: {Name}, возраст: {Age}, должность: {Position}, стаж: {Experience} лет");
    }

    public override bool Equals(object? obj)
    {
        return obj is Employee other
            && base.Equals(other)
            && Experience == other.Experience
            && Position == other.Position;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(base.GetHashCode(), Experience, Position);
    }

    public override object Clone()
    {
        return new Employee(this);
    }
}
