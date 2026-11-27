namespace Lab10.Library;

public class Student : Person
{
    private int course;
    private double averageGrade;

    public int Course
    {
        get => course;
        set => course = value >= 1 && value <= 6 ? value : 1;
    }

    public double AverageGrade
    {
        get => averageGrade;
        set => averageGrade = value >= 0 && value <= 5 ? value : 0;
    }

    public Student() : base()
    {
        Course = 1;
        AverageGrade = 0;
    }

    public Student(string name, int age, string gender, int course, double averageGrade)
        : base(name, age, gender)
    {
        Course = course;
        AverageGrade = averageGrade;
    }

    public Student(Student other) : base(other)
    {
        Course = other.Course;
        AverageGrade = other.AverageGrade;
    }

    public override void Init()
    {
        base.Init();

        Console.Write("Курс (1-6): ");
        if (int.TryParse(Console.ReadLine(), out var enteredCourse))
            Course = enteredCourse;

        Console.Write("Средний балл (0-5): ");
        if (double.TryParse(Console.ReadLine(), out var enteredGrade))
            AverageGrade = enteredGrade;
    }

    public override void RandomInit()
    {
        base.RandomInit();
        Course = Random.Shared.Next(1, 7);
        AverageGrade = Math.Round(Random.Shared.NextDouble() * 5, 2);
    }

    public override void Show()
    {
        Console.WriteLine($"Студент: {Name}, возраст: {Age}, курс: {Course}, средний балл: {AverageGrade:F2}");
    }

    public override bool Equals(object? obj)
    {
        return obj is Student other
            && base.Equals(other)
            && Course == other.Course
            && AverageGrade == other.AverageGrade;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(base.GetHashCode(), Course, AverageGrade);
    }

    public override object Clone()
    {
        return new Student(this);
    }
}
