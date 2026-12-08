using CollectionsApp.Models;

namespace CollectionsApp;

public static class DictionaryDemo
{
    public static void Run()
    {
        Console.WriteLine("===== Dictionary<TKey, TValue> =====");

        Dictionary<int, Student> studentsById = new();

        studentsById.Add(
            401,
            new Student(401, "Ana Lopez", 20, "Computer Science"));

        studentsById.Add(
            402,
            new Student(402, "Luis Perez", 22, "Mathematics"));

        bool wasAdded = studentsById.TryAdd(
            402,
            new Student(402, "Different Student", 22, "Mathematics"));

        Console.WriteLine($"Added duplicate ID: {wasAdded}");

        studentsById[403] = new Student(403, "Sara Kim", 21, "Physics");

        Student ana = studentsById[401];
        Console.WriteLine(ana);

        if (studentsById.TryGetValue(402, out Student? luis))
        {
            Console.WriteLine($"Found: {luis}");
        }
        else
        {
            Console.WriteLine("Student 402 was not found.");
        }

        Console.WriteLine(
            $"Contains student 401: {studentsById.ContainsKey(401)}");

        Console.WriteLine(
            $"Contains Ana: {studentsById.ContainsValue(ana)}");

        foreach (int studentId in studentsById.Keys)
        {
            Console.WriteLine($"Key: {studentId}");
        }

        foreach (Student student in studentsById.Values)
        {
            Console.WriteLine($"Value: {student}");
        }

        foreach (KeyValuePair<int, Student> entry in studentsById)
        {
            Console.WriteLine($"{entry.Key}: {entry.Value}");
        }

        studentsById[403] =
            new Student(403, "Sara Kim", 22, "Data Science");

        bool wasRemoved = studentsById.Remove(402);
        Console.WriteLine($"Student 402 removed: {wasRemoved}");

        studentsById.Clear();
        Console.WriteLine($"Dictionary count: {studentsById.Count}");
    }

    public static void Exercises()
    {
        Console.WriteLine("----- Dictionary<TKey, TValue> exercises -----");

        Dictionary<int, Student> studentsById = new();

        Console.WriteLine("1. Add three students:");
        studentsById.Add(411, new Student(411, "Ana Lopez", 20, "Computer Science"));
        studentsById.Add(412, new Student(412, "Luis Perez", 22, "Mathematics"));
        studentsById.Add(413, new Student(413, "Sara Kim", 21, "Physics"));
        PrintAll(studentsById);

        Console.WriteLine("2. Try to add a duplicate ID:");
        bool wasAdded = studentsById.TryAdd(411, new Student(411, "Omar Diaz", 23, "Engineering"));
        Console.WriteLine($"Duplicate 411 added: {wasAdded}");

        Console.WriteLine("3. Update a student with the indexer:");
        studentsById[412] = new Student(412, "Luis Perez", 23, "Data Science");
        Console.WriteLine(studentsById[412]);

        Console.WriteLine("4. Search for a missing ID:");
        if (studentsById.TryGetValue(499, out Student? missing))
        {
            Console.WriteLine($"Found: {missing}");
        }
        else
        {
            Console.WriteLine("Student 499 was not found.");
        }

        Console.WriteLine("5. Remove a student:");
        bool wasRemoved = studentsById.Remove(413);
        Console.WriteLine($"Student 413 removed: {wasRemoved}");
        PrintAll(studentsById);
    }

    private static void PrintAll(Dictionary<int, Student> studentsById)
    {
        foreach (KeyValuePair<int, Student> entry in studentsById)
        {
            Console.WriteLine($"{entry.Key}: {entry.Value}");
        }
    }
}
