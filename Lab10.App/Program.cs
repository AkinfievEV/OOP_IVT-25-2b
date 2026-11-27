using Lab10.Library;

var people = new Person[]
{
    new Person("Иванов Иван", 45, "Мужской"),
    new Student("Петров Петр", 19, "Мужской", 2, 4.5),
    new Student("Сидорова Анна", 20, "Женский", 3, 4.8),
    new Employee("Кузнецов Олег", 38, "Мужской", 12, "Бухгалтер"),
    new Teacher("Смирнова Елена", 50, "Женский", 25, "Доцент", "Математика"),
    new Teacher("Орлов Павел", 41, "Мужской", 15, "Преподаватель", "Информатика")
};

Console.WriteLine("*** Обычный (невиртуальный) метод ***");
foreach (Person person in people)
    person.ShowNonVirtual();

Console.WriteLine("\n*** Виртуальный вызов Show() через базовый тип ***");
foreach (Person person in people)
    person.Show();

Console.WriteLine("\n*** Сортировка по имени через IComparable ***");
Array.Sort(people);
foreach (var person in people)
    person.Show();

Console.WriteLine("\n*** Сортировка по возрасту через IComparer ***");
Array.Sort(people, new AgeComparer());
foreach (var person in people)
    person.Show();

Console.Write("\nВведите возраст для бинарного поиска: ");
if (int.TryParse(Console.ReadLine(), out int age))
{
    int index = PersonQueries.BinarySearchByAge(people, age);
    Console.WriteLine(index >= 0
        ? $"Найдено: {people[index].Name}, возраст {people[index].Age}"
        : "Человек с таким возрастом не найден.");
}

Console.WriteLine("\n*** Запрос 1: студенты указанного курса ***");
Console.Write("Введите курс (1-6): ");
if (int.TryParse(Console.ReadLine(), out int course))
    PrintNames(PersonQueries.GetStudentsByCourse(people, course));

Console.WriteLine("\n*** Запрос 2: преподаватели указанной кафедры ***");
Console.Write("Введите кафедру: ");
var department = Console.ReadLine() ?? "";
PrintNames(PersonQueries.GetTeachersByDepartment(people, department));

Console.WriteLine("\n*** Запрос 3: сотрудники с заданным стажем ***");
Console.Write("Введите минимальный стаж: ");
if (int.TryParse(Console.ReadLine(), out int experience))
    PrintNames(PersonQueries.GetEmployeesByExperience(people, experience));

Console.WriteLine("\n*** Запрос 4: количество мужчин ***");
Console.WriteLine(PersonQueries.CountByGender(people, "Мужской"));

Console.WriteLine("\n*** Массив IInit ***");
IInit[] initializable =
{
    new Person(),
    new Student(),
    new Employee(),
    new Teacher(),
    new Device()
};

foreach (var item in initializable)
{
    item.RandomInit();
    if (item is Person person)
        person.Show();
    else if (item is Device device)
        device.Show();
}

Console.WriteLine("\n*** Init() для выбранного объекта ***");
var manualPerson = new Person();
manualPerson.Init();
manualPerson.Show();

Console.WriteLine("\n*** Клонирование ***");
var original = new Student("Алексеев Алексей", 21, "Мужской", 3, 4.2);
original.Interests = new[] { "Музыка", "Программирование" };

var shallowCopy = original.ShallowCopy();
var deepCopy = (Student)original.Clone();

original.Interests[0] = "Изменено";

Console.WriteLine($"Исходный объект: {original.Interests[0]}");
Console.WriteLine($"Поверхностная копия: {shallowCopy.Interests[0]}");
Console.WriteLine($"Глубокая копия: {deepCopy.Interests[0]}");

static void PrintNames(IEnumerable<string> names)
{
    var result = names.ToList();

    if (result.Count == 0)
    {
        Console.WriteLine("Подходящие объекты не найдены.");
        return;
    }

    foreach (var name in result)
        Console.WriteLine(name);
}
