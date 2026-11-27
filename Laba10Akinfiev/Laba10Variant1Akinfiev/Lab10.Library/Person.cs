namespace Lab10.Library;

public interface IInit
{
    void Init();
    void RandomInit();
}

public class Person : IInit, IComparable<Person>, ICloneable
{
    private string name;
    private int age;
    private string gender;
    private string[] interests;

    public string Name
    {
        get => name;
        set => name = string.IsNullOrWhiteSpace(value) ? "Не указано" : value.Trim();
    }

    public int Age
    {
        get => age;
        set => age = value > 0 && value <= 120 ? value : 1;
    }

    public string Gender
    {
        get => gender;
        set => gender = value is "Мужской" or "Женский" ? value : "Не указан";
    }

    public string[] Interests
    {
        get => interests;
        set => interests = value ?? Array.Empty<string>();
    }

    public Person()
    {
        name = "Не указано";
        age = 1;
        gender = "Не указан";
        interests = Array.Empty<string>();
    }

    public Person(string name, int age, string gender, string[]? interests = null)
    {
        this.name = "Не указано";
        this.age = 1;
        this.gender = "Не указан";
        this.interests = Array.Empty<string>();

        Name = name;
        Age = age;
        Gender = gender;
        Interests = interests ?? Array.Empty<string>();
    }

    public Person(Person other)
    {
        Name = other.Name;
        Age = other.Age;
        Gender = other.Gender;
        Interests = (string[])other.Interests.Clone();
    }

    public virtual void Init()
    {
        Console.Write("ФИО: ");
        Name = Console.ReadLine() ?? "";

        Console.Write("Возраст: ");
        if (int.TryParse(Console.ReadLine(), out var enteredAge))
            Age = enteredAge;

        Console.Write("Пол (Мужской/Женский): ");
        Gender = Console.ReadLine() ?? "";
    }

    public virtual void RandomInit()
    {
        var random = Random.Shared;
        Name = $"Персона {random.Next(1, 1000)}";
        Age = random.Next(18, 70);
        Gender = random.Next(2) == 0 ? "Мужской" : "Женский";
        Interests = new[] { "Чтение", "Спорт" };
    }

    public void ShowNonVirtual()
    {
        Console.WriteLine($"Базовый метод: {Name}, возраст: {Age}, пол: {Gender}");
    }

    public virtual void Show()
    {
        Console.WriteLine($"Персона: {Name}, возраст: {Age}, пол: {Gender}");
    }

    public int CompareTo(Person? other)
    {
        if (other is null)
            return 1;

        return string.Compare(Name, other.Name, StringComparison.CurrentCulture);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not Person other)
            return false;

        return Name == other.Name
            && Age == other.Age
            && Gender == other.Gender;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Name, Age, Gender);
    }

    public virtual object Clone()
    {
        return new Person(this);
    }

    public Person ShallowCopy()
    {
        return (Person)MemberwiseClone();
    }
}
