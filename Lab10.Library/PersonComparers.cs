namespace Lab10.Library;

public class AgeComparer : IComparer<Person>
{
    public int Compare(Person? first, Person? second)
    {
        if (first is null)
            return second is null ? 0 : -1;

        if (second is null)
            return 1;

        return first.Age.CompareTo(second.Age);
    }
}

public static class PersonQueries
{
    public static List<string> GetStudentsByCourse(IEnumerable<Person> people, int course)
    {
        return people
            .OfType<Student>()
            .Where(student => student.Course == course)
            .Select(student => student.Name)
            .ToList();
    }

    public static List<string> GetTeachersByDepartment(IEnumerable<Person> people, string department)
    {
        return people
            .OfType<Teacher>()
            .Where(teacher => teacher.Department.Equals(department, StringComparison.OrdinalIgnoreCase))
            .Select(teacher => teacher.Name)
            .ToList();
    }

    public static List<string> GetEmployeesByExperience(IEnumerable<Person> people, int minimumExperience)
    {
        return people
            .OfType<Employee>()
            .Where(employee => employee.Experience >= minimumExperience)
            .Select(employee => employee.Name)
            .ToList();
    }

    public static int CountByGender(IEnumerable<Person> people, string gender)
    {
        return people.Count(person => person.Gender == gender);
    }

    public static int BinarySearchByAge(Person[] sortedPeople, int age)
    {
        int left = 0;
        int right = sortedPeople.Length - 1;

        while (left <= right)
        {
            int middle = left + (right - left) / 2;
            int comparison = sortedPeople[middle].Age.CompareTo(age);

            if (comparison == 0)
                return middle;

            if (comparison < 0)
                left = middle + 1;
            else
                right = middle - 1;
        }

        return -1;
    }
}
