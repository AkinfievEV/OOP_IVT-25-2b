using System;

class Time
{
    int hours;
    int min;

    public static int ObjectCount { get; private set; } = 0;

    public int TotalMin
    {
        get { return hours * 60 + min; }
    }

    public Time()
    {
        hours = 0;
        min = 0;
        ObjectCount++;
    }

    public Time(int hours, int min)
    {
        if (hours < 0 || min < 0 || min > 59)
            throw new ArgumentException("Неверное значение времени.");

        this.hours = hours;
        this.min = min;
        ObjectCount++;
    }

    public Time AddMin(int value)
    {
        if (value < 0)
            throw new ArgumentException("Минуты не могут быть отрицательными.");

        return FromTotalMin(TotalMin + value);
    }

    public static Time AddMinStatic(Time time, int value)
    {
        return time.AddMin(value);
    }

    static Time FromTotalMin(int value)
    {
        return new Time(value / 60, value % 60);
    }

    public override string ToString()
    {
        return $"{hours:D2}:{min:D2}";
    }

    public static Time operator ++(Time time)
    {
        return FromTotalMin(time.TotalMin + 1);
    }

    public static Time operator --(Time time)
    {
        if (time.TotalMin == 0)
            return new Time(0, 0);

        return FromTotalMin(time.TotalMin - 1);
    }

    public static explicit operator int(Time time)
    {
        return time.hours;
    }

    public static implicit operator bool(Time time)
    {
        return time.hours != 0 && time.min != 0;
    }

    public static Time operator +(Time time, int value)
    {
        return time.AddMin(value);
    }

    public static Time operator +(int value, Time time)
    {
        return time.AddMin(value);
    }

    public static Time operator -(Time time, int value)
    {
        if (value < 0 || value > time.TotalMin)
            throw new ArgumentException("Результат не может быть отрицательным.");

        return FromTotalMin(time.TotalMin - value);
    }

    public static Time operator -(int value, Time time)
    {
        if (value < time.TotalMin)
            throw new ArgumentException("Результат не может быть отрицательным.");

        return FromTotalMin(value - time.TotalMin);
    }
}

class TimeArray
{
    Time[] times;
    static Random random = new Random();

    public static int ObjectCount { get; private set; } = 0;

    public int Length
    {
        get { return times.Length; }
    }

    public TimeArray()
    {
        times = new Time[0];
        ObjectCount++;
    }

    public TimeArray(int size) : this(size, true)
    {
    }

    public TimeArray(int size, bool isRandom)
    {
        if (size < 0)
            throw new ArgumentException("Размер массива не может быть отрицательным.");

        times = new Time[size];

        for (int i = 0; i < size; i++)
        {
            if (isRandom)
                times[i] = new Time(random.Next(0, 24), random.Next(0, 60));
            else
                times[i] = UserInterface.ReadTime();
        }

        ObjectCount++;
    }

    public Time this[int index]
    {
        get
        {
            if (index < 0 || index >= times.Length)
                throw new ArgumentException("Неверный индекс.");

            return times[index];
        }
        set
        {
            if (index < 0 || index >= times.Length)
                throw new ArgumentException("Неверный индекс.");

            times[index] = value;
        }
    }

    public void Print()
    {
        for (int i = 0; i < times.Length; i++)
            Console.WriteLine($"[{i}] {times[i]}");
    }
}

class UserInterface
{
    public static int ReadInt(string mess, int min, int max)
    {
        int value;

        while (true)
        {
            Console.Write(mess);

            if (int.TryParse(Console.ReadLine(), out value) &&
                value >= min && value <= max)
                return value;

            Console.WriteLine($"Введите число от {min} до {max}.");
        }
    }

    public static Time ReadTime()
    {
        int hours = ReadInt("Часы: ", 0, 1000000);
        int min = ReadInt("Минуты: ", 0, 59);

        return new Time(hours, min);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("ПРАКТИЧЕСКАЯ РАБОТА №9");

        Console.WriteLine("\nЧАСТЬ 1. КЛАСС TIME");

        Time firstTime = new Time(2, 45);
        Time secondTime = new Time(1, 30);

        Console.WriteLine($"Первое время: {firstTime}");
        Console.WriteLine($"Второе время: {secondTime}");

        Console.WriteLine($"Метод класса: {firstTime.AddMin(30)}");
        Console.WriteLine($"Статический метод: {Time.AddMinStatic(secondTime, 45)}");

        Console.WriteLine("\nЧАСТЬ 2. ПЕРЕГРУЗКА ОПЕРАТОРОВ");

        Time time = new Time(3, 40);

        Console.WriteLine($"Исходное время: {time}");
        Console.WriteLine($"++: {++time}");
        Console.WriteLine($"--: {--time}");
        Console.WriteLine($"Преобразование в int: {(int)time}");
        Console.WriteLine($"Преобразование в bool: {(bool)time}");

        Console.WriteLine($"Time + int: {time + 25}");
        Console.WriteLine($"int + Time: {25 + time}");
        Console.WriteLine($"Time - int: {time - 20}");
        Console.WriteLine($"int - Time: {300 - time}");

        Console.WriteLine("\nЧАСТЬ 3. МАССИВ ОБЪЕКТОВ TIME");

        int size = UserInterface.ReadInt("Размер массива: ", 0, 1000);

        int choice = UserInterface.ReadInt(
            "Заполнение (1 - случайное, 2 - ручное): ", 1, 2);

        TimeArray timeArray;

        if (choice == 1)
            timeArray = new TimeArray(size);
        else
            timeArray = new TimeArray(size, false);

        Console.WriteLine("\nЭлементы массива:");
        timeArray.Print();

        if (timeArray.Length > 0)
        {
            int sum = 0;

            for (int i = 0; i < timeArray.Length; i++)
                sum += timeArray[i].TotalMin;

            double avg = (double)sum / timeArray.Length;

            int avgHours = (int)avg / 60;
            int avgMin = (int)Math.Round(avg % 60);

            if (avgMin == 60)
            {
                avgHours++;
                avgMin = 0;
            }

            Time avgTime = new Time(avgHours, avgMin);

            Console.WriteLine($"\nСреднее количество минут: {avg:F2}");
            Console.WriteLine($"Среднее время: {avgTime}");

            int index = UserInterface.ReadInt(
                $"Введите индекс (0 - {timeArray.Length - 1}): ",
                0, timeArray.Length - 1);

            Console.WriteLine($"Элемент массива: {timeArray[index]}");
        }
        else
        {
            Console.WriteLine("Массив пуст.");
        }

        Console.WriteLine("\nСТАТИСТИКА");
        Console.WriteLine($"Создано объектов Time: {Time.ObjectCount}");
        Console.WriteLine($"Создано объектов TimeArray: {TimeArray.ObjectCount}");

        Console.WriteLine("\nПрограмма завершена.");
    }
}