using System;
using System.Linq;

namespace StudentLab
{
// П.1, П.6: Клас Student з реалізацією інтерфейсу IComparable<Student>
public class Student : IComparable<Student>
{
private string surname;
private int[] grades;

    public string Surname
    {
        get => surname;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Surname cannot be empty");
            surname = value;
        }
    }

    // П.1: Конструктор з перевіркою оцінок (від 1 до 12) та глибоким копіюванням масиву
    public Student(string surname, params int[] grades)
    {
        Surname = surname;
        if (grades == null)
        {
            this.grades = Array.Empty<int>();
        }
        else
        {
            this.grades = new int[grades.Length];
            for (int i = 0; i < grades.Length; i++)
            {
                ValidateGrade(grades[i]);
                this.grades[i] = grades[i];
            }
        }
    }

    // П.1: Конструктор копіювання
    public Student(Student other)
    {
        if (other == null) throw new ArgumentNullException(nameof(other));
        surname = other.surname;
        grades = (int[])other.grades.Clone();
    }

    private static void ValidateGrade(int grade)
    {
        if (grade < 1 || grade > 12)
            throw new ArgumentOutOfRangeException(nameof(grade), "Grade must be between 1 and 12");
    }

    // П.2: Властивість Average (середній бал, 0 якщо оцінок немає)
    public double Average => grades.Length == 0 ? 0.0 : grades.Average();

    // П.3: Індексатор для доступу до оцінок з перевіркою меж та валідності оцінки
    public int this[int index]
    {
        get
        {
            if (index < 0 || index >= grades.Length)
                throw new IndexOutOfRangeException($"Index {index} is out of range");
            return grades[index];
        }
        set
        {
            if (index < 0 || index >= grades.Length)
                throw new IndexOutOfRangeException($"Index {index} is out of range");
            ValidateGrade(value);
            grades[index] = value;
        }
    }

    // П.4: Метод підрахунку оцінок за умовою (предикатом)
    public int CountGrades(Predicate<int> condition)
    {
        int count = 0;
        foreach (int g in grades)
        {
            if (condition(g)) count++;
        }
        return count;
    }

    // П.5: Перевантаження операторів рівності == та !=, Equals та GetHashCode
    public static bool operator ==(Student a, Student b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return a.surname == b.surname && a.grades.SequenceEqual(b.grades);
    }

    public static bool operator !=(Student a, Student b) => !(a == b);

    public override bool Equals(object obj) => obj is Student other && this == other;

    public override int GetHashCode()
    {
        HashCode hash = new HashCode();
        hash.Add(surname);
        foreach (int g in grades) hash.Add(g);
        return hash.ToHashCode();
    }

    // П.6: Оператори порівняння <, > та реалізація IComparable<Student> за середнім балом
    public int CompareTo(Student other)
    {
        if (other is null) return 1;
        return Average.CompareTo(other.Average);
    }

    public static bool operator <(Student a, Student b) => a.CompareTo(b) < 0;
    public static bool operator >(Student a, Student b) => a.CompareTo(b) > 0;

    // П.7: Оператори ++ та -- (кожна оцінка +1 / -1 в межах [1..12])
    public static Student operator ++(Student s)
    {
        Student copy = new Student(s);
        for (int i = 0; i < copy.grades.Length; i++)
        {
            if (copy.grades[i] < 12) copy.grades[i]++;
        }
        return copy;
    }

    public static Student operator --(Student s)
    {
        Student copy = new Student(s);
        for (int i = 0; i < copy.grades.Length; i++)
        {
            if (copy.grades[i] > 1) copy.grades[i]--;
        }
        return copy;
    }

    // П.
    8: Явне приведення типу (double)s -> середній бал
    public static explicit operator double(Student s) => s.Average;

    // П.9: Метод Retake — повертає копію студента із заміненою оцінкою за індексом
    public Student Retake(int index, int newGrade)
    {
        Student copy = new Student(this);
        copy[index] = newGrade;
        return copy;
    }

    // П.9: Метод Rename — повертає копію студента з новим прізвищем
    public Student Rename(string newSurname)
    {
        Student copy = new Student(this);
        copy.Surname = newSurname;
        return copy;
    }

    // П.10: Перевизначений метод ToString() у форматі з розділу 3
    public override string ToString()
    {
        return $"{surname}: {string.Join(", ", grades)} (avg {Average:F2})";
    }
}

class Program
{
    // П.10: Метод Main, що демонструє всі пункти завдання
    static void Main()
    {
        Student kovalenko = new Student("Kovalenko", 10, 11, 9, 12);
        Student petrenko = new Student("Petrenko", 7, 8, 6);
        Student shevchenko = new Student("Shevchenko", 12, 11, 12);

        Console.WriteLine(kovalenko);
        Console.WriteLine(petrenko);
        Console.WriteLine(shevchenko);

        // П.3: Індексатор та обробка виходу за межі
        Console.WriteLine($"kovalenko[2] = {kovalenko[2]}");
        try
        {
            Console.WriteLine(kovalenko[10]);
        }
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        // П.4: Підрахунок оцінок за умовою
        Console.WriteLine($"Kovalenko, grades >= 10: {kovalenko.CountGrades(g => g >= 10)}");
        Console.WriteLine($"Petrenko, grades < 7: {petrenko.CountGrades(g => g < 7)}");

        // П.5: Копіювання та порівняння ==, !=
        Student copy = new Student(kovalenko);
        Console.WriteLine($"copy == kovalenko: {copy == kovalenko}");
        Console.WriteLine($"ReferenceEquals: {ReferenceEquals(copy, kovalenko)}");

        copy[0] = 5;
        Console.WriteLine($"Original: {kovalenko}");
        Console.WriteLine($"Copy: {copy}");
        Console.WriteLine($"copy != kovalenko: {copy != kovalenko}");

        // П.6: Порівняння <, > та сортування масиву через IComparable
        Console.WriteLine($"petrenko < kovalenko: {petrenko < kovalenko}");
        Student[] group = { kovalenko, petrenko, shevchenko };
        Array.Sort(group);
        Console.WriteLine("Sorted by average:");
        foreach (var st in group)
            Console.WriteLine(st);

        // П.7: Оператори ++ та --
        Console.WriteLine($"petrenko++: {petrenko++}");
        Console.WriteLine($"shevchenko++: {shevchenko++}");
        Console.WriteLine($"kovalenko--: {kovalenko--}");
        Console.WriteLine($"Original: {petrenko}");

        // П.8: Явне приведення до double
        Console.WriteLine($"(double)shevchenko = {(double)shevchenko:F2}");

        // П.9: Методи Retake та Rename
        Student retake = petrenko.Retake(2, 9);
        Console.WriteLine($"Retake: {retake}");
        Console.WriteLine($"Original: {petrenko}");

        Student renamed = petrenko.Rename("Bondar");
        Console.WriteLine($"Renamed: {renamed}");
    }
}
}
