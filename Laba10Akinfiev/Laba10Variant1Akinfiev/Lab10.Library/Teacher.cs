namespace Lab10.Library;

public class Teacher : Employee
{
    private string department;

    public string Department
    {
        get => department;
        set => department = string.IsNullOrWhiteSpace(value) ? "Не указана" : value.Trim();
    }

    public Teacher() : base()
    {
        Department = "Не указана";
    }

    public Teacher(string name, int age, string gender, int experience, string position, string department)
        : base(name, age, gender, experience, position)
    {
        Department = department;
    }

    public Teacher(Teacher other) : base(other)
    {
        Department = other.Department;
    }

    public override void Init()
    {
        base.Init();

        Console.Write("Кафедра: ");
        Department = Console.ReadLine() ?? "";
    }

    public override void RandomInit()
    {
        base.RandomInit();
        Position = "Преподаватель";
        Department = Random.Shared.Next(2) == 0 ? "Информатика" : "Математика";
        Experience = Random.Shared.Next(1, 41);
    }

    public override void Show()
    {
        Console.WriteLine($"Преподаватель: {Name}, кафедра: {Department}, должность: {Position}, стаж: {Experience} лет");
    }

    public override bool Equals(object? obj)
    {
        return obj is Teacher other
            && base.Equals(other)
            && Department == other.Department;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(base.GetHashCode(), Department);
    }

    public override object Clone()
    {
        return new Teacher(this);
    }
}
