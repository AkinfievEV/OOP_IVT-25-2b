using Lab10.Library;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lab10.Tests;

[TestClass]
public class PersonTests
{
    [TestMethod]
    public void PersonConstructor_SetsValues()
    {
        var person = new Person("Иванов", 25, "Мужской");

        Assert.AreEqual("Иванов", person.Name);
        Assert.AreEqual(25, person.Age);
        Assert.AreEqual("Мужской", person.Gender);
    }

    [TestMethod]
    public void AgeProperty_InvalidValueSetsDefault()
    {
        var person = new Person();
        person.Age = 150;

        Assert.AreEqual(1, person.Age);
    }

    [TestMethod]
    public void StudentCourse_InvalidValueSetsDefault()
    {
        var student = new Student();
        student.Course = 10;

        Assert.AreEqual(1, student.Course);
    }

    [TestMethod]
    public void StudentGrade_InvalidValueSetsZero()
    {
        var student = new Student();
        student.AverageGrade = 6;

        Assert.AreEqual(0, student.AverageGrade);
    }

    [TestMethod]
    public void Equals_SamePersonReturnsTrue()
    {
        var first = new Person("Петров", 20, "Мужской");
        var second = new Person("Петров", 20, "Мужской");

        Assert.IsTrue(first.Equals(second));
    }

    [TestMethod]
    public void RandomInit_CreatesValidStudent()
    {
        var student = new Student();
        student.RandomInit();

        Assert.IsTrue(student.Age >= 1 && student.Age <= 120);
        Assert.IsTrue(student.Course >= 1 && student.Course <= 6);
        Assert.IsTrue(student.AverageGrade >= 0 && student.AverageGrade <= 5);
    }

    [TestMethod]
    public void CompareTo_SortsByName()
    {
        var first = new Person("Андреев", 20, "Мужской");
        var second = new Person("Борисов", 20, "Мужской");

        Assert.IsTrue(first.CompareTo(second) < 0);
    }

    [TestMethod]
    public void AgeComparer_SortsByAge()
    {
        var people = new Person[]
        {
            new Person("Петров", 40, "Мужской"),
            new Person("Иванов", 20, "Мужской")
        };

        Array.Sort(people, new AgeComparer());

        Assert.AreEqual(20, people[0].Age);
        Assert.AreEqual(40, people[1].Age);
    }

    [TestMethod]
    public void BinarySearchByAge_FindsPerson()
    {
        var people = new Person[]
        {
            new Person("Иванов", 20, "Мужской"),
            new Person("Петров", 30, "Мужской"),
            new Person("Сидоров", 40, "Мужской")
        };

        var index = PersonQueries.BinarySearchByAge(people, 30);

        Assert.AreEqual(1, index);
    }

    [TestMethod]
    public void BinarySearchByAge_ReturnsMinusOneWhenNotFound()
    {
        var people = new Person[]
        {
            new Person("Иванов", 20, "Мужской"),
            new Person("Петров", 30, "Мужской")
        };

        Assert.AreEqual(-1, PersonQueries.BinarySearchByAge(people, 25));
    }

    [TestMethod]
    public void GetStudentsByCourse_ReturnsOnlyRequiredCourse()
    {
        Person[] people =
        {
            new Student("Иванов", 19, "Мужской", 2, 4.0),
            new Student("Петров", 20, "Мужской", 3, 4.5),
            new Teacher("Сидоров", 40, "Мужской", 10, "Доцент", "Математика")
        };

        var result = PersonQueries.GetStudentsByCourse(people, 2);

        CollectionAssert.AreEqual(new[] { "Иванов" }, result);
    }

    [TestMethod]
    public void GetTeachersByDepartment_ReturnsRequiredDepartment()
    {
        Person[] people =
        {
            new Teacher("Иванов", 40, "Мужской", 10, "Доцент", "Математика"),
            new Teacher("Петров", 45, "Мужской", 15, "Доцент", "Физика")
        };

        var result = PersonQueries.GetTeachersByDepartment(people, "математика");

        CollectionAssert.AreEqual(new[] { "Иванов" }, result);
    }

    [TestMethod]
    public void GetEmployeesByExperience_ReturnsEmployeesWithEnoughExperience()
    {
        Person[] people =
        {
            new Employee("Иванов", 40, "Мужской", 3, "Инженер"),
            new Employee("Петров", 45, "Мужской", 10, "Бухгалтер"),
            new Teacher("Сидоров", 50, "Мужской", 20, "Доцент", "Физика")
        };

        var result = PersonQueries.GetEmployeesByExperience(people, 10);

        CollectionAssert.AreEqual(new[] { "Петров", "Сидоров" }, result);
    }

    [TestMethod]
    public void Clone_CopiesInterestsIndependently()
    {
        var original = new Student("Иванов", 20, "Мужской", 2, 4.5)
        {
            Interests = new[] { "Спорт", "Музыка" }
        };

        var clone = (Student)original.Clone();
        original.Interests[0] = "Изменено";

        Assert.AreEqual("Спорт", clone.Interests[0]);
    }

    [TestMethod]
    public void ShallowCopy_SharesInterestsArray()
    {
        var original = new Person("Иванов", 20, "Мужской", new[] { "Спорт" });
        var copy = original.ShallowCopy();

        original.Interests[0] = "Изменено";

        Assert.AreEqual("Изменено", copy.Interests[0]);
    }
}
