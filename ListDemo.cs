using CollectionsApp.Models;

namespace CollectionsApp;

public static class ListDemo
{
    public static void Run()
    {
        Console.WriteLine("===== List<T> =====");

        List<Student> students = new();

        students.Add(new Student(101, "Ana Lopez", 20, "Computer Science"));
        students.Add(new Student(102, "Luis Perez", 22, "Mathematics"));

        students.AddRange(
        [
            new Student(103, "Sara Kim", 21, "Physics"),
            new Student(104, "Omar Diaz", 23, "Engineering")
        ]);

        Console.WriteLine($"Student count: {students.Count}");
        Console.WriteLine($"First student: {students[0]}");

        foreach (Student student in students)
        {
            Console.WriteLine(student);
        }

        students.Insert(1, new Student(105, "Mia Chen", 19, "Biology"));

        Student? computerScienceStudent =
            students.Find(student => student.Major == "Computer Science");

        if (computerScienceStudent is not null)
        {
            Console.WriteLine($"Found: {computerScienceStudent}");
        }

        List<Student> olderStudents =
            students.FindAll(student => student.Age >= 21);

        Console.WriteLine("Students age 21 or older:");
        foreach (Student student in olderStudents)
        {
            Console.WriteLine(student);
        }

        bool hasEngineeringStudent =
            students.Exists(student => student.Major == "Engineering");

        Console.WriteLine($"Has an engineering student: {hasEngineeringStudent}");

        var sortedStudents = students.OrderBy(s => s.Age).ToList();

        Console.WriteLine("Sorted by age:");
        foreach (Student student in sortedStudents)
        {
            Console.WriteLine(student);
        }

        students.RemoveAt(0);

        int removedCount =
            students.RemoveAll(student => student.Major == "Mathematics");

        Console.WriteLine($"Removed {removedCount} mathematics student(s).");

        students.Clear();
        Console.WriteLine($"Student count after Clear: {students.Count}");
    }

    public static void Exercises()
    {
        Console.WriteLine("----- List<T> exercises -----");

        List<Student> students =
        [
            new Student(101, "Ana Lopez", 20, "Computer Science"),
            new Student(102, "Luis Perez", 22, "Mathematics"),
            new Student(103, "Sara Kim", 21, "Physics"),
            new Student(104, "Omar Diaz", 23, "Engineering")
        ];

        Console.WriteLine("1. Add a fifth student:");
        students.Add(new Student(105, "Mia Chen", 19, "Biology"));
        foreach (Student student in students)
        {
            Console.WriteLine(student);
        }

        Console.WriteLine("2. Students at least 22 years old:");
        List<Student> students22Plus = students.FindAll(student => student.Age >= 22);
        foreach (Student student in students22Plus)
        {
            Console.WriteLine(student);
        }

        Console.WriteLine("3. Remove Biology students:");
        int removedCount = students.RemoveAll(student => student.Major == "Biology");
        Console.WriteLine($"Removed {removedCount} Biology student(s). Remaining:");
        foreach (Student student in students)
        {
            Console.WriteLine(student);
        }
    }
}
