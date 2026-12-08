using CollectionsApp.Models;

namespace CollectionsApp;

public static class StackDemo
{
    public static void Run()
    {
        Console.WriteLine("===== Stack<T> =====");

        Stack<Student> recentlyViewedStudents = new();

        recentlyViewedStudents.Push(
            new Student(301, "Ana Lopez", 20, "Computer Science"));
        recentlyViewedStudents.Push(
            new Student(302, "Luis Perez", 22, "Mathematics"));
        recentlyViewedStudents.Push(
            new Student(303, "Sara Kim", 21, "Physics"));

        Console.WriteLine($"History size: {recentlyViewedStudents.Count}");

        Student topStudent = recentlyViewedStudents.Peek();
        Console.WriteLine($"Most recently viewed: {topStudent}");

        Student removedStudent = recentlyViewedStudents.Pop();
        Console.WriteLine($"Removed from history: {removedStudent}");

        if (recentlyViewedStudents.TryPeek(out Student? top))
        {
            Console.WriteLine($"Top: {top}");
        }

        while (recentlyViewedStudents.TryPop(out Student? currentStudent))
        {
            Console.WriteLine($"Undo view of: {currentStudent}");
        }

        Student omar = new(304, "Omar Diaz", 23, "Engineering");
        recentlyViewedStudents.Push(omar);

        Console.WriteLine(
            $"Omar is in the stack: {recentlyViewedStudents.Contains(omar)}");

        Student[] history = recentlyViewedStudents.ToArray();

        foreach (Student student in history)
        {
            Console.WriteLine(student);
        }

        recentlyViewedStudents.Clear();
    }

    public static void Exercises()
    {
        Console.WriteLine("----- Stack<T> exercises -----");

        Stack<Student> stack = new();

        Console.WriteLine("1. Push four students:");
        stack.Push(new Student(311, "Ana Lopez", 20, "Computer Science"));
        stack.Push(new Student(312, "Luis Perez", 22, "Mathematics"));
        stack.Push(new Student(313, "Sara Kim", 21, "Physics"));
        stack.Push(new Student(314, "Omar Diaz", 23, "Engineering"));
        Console.WriteLine($"Stack size: {stack.Count}");

        Console.WriteLine("2. Pop the two most recent:");
        Console.WriteLine($"Popped: {stack.Pop()}");
        Console.WriteLine($"Popped: {stack.Pop()}");

        Console.WriteLine("3. New top (TryPeek):");
        if (stack.TryPeek(out Student? top))
        {
            Console.WriteLine($"Top: {top}");
        }
        else
        {
            Console.WriteLine("The stack is empty.");
        }
    }
}
