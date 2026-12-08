using CollectionsApp.Models;

namespace CollectionsApp;

public static class QueueDemo
{
    public static void Run()
    {
        Console.WriteLine("===== Queue<T> =====");

        Queue<Student> registrationQueue = new();

        registrationQueue.Enqueue(new Student(201, "Ana Lopez", 20, "Computer Science"));
        registrationQueue.Enqueue(new Student(202, "Luis Perez", 22, "Mathematics"));
        registrationQueue.Enqueue(new Student(203, "Sara Kim", 21, "Physics"));

        Console.WriteLine($"Students waiting: {registrationQueue.Count}");

        Student nextStudent = registrationQueue.Peek();
        Console.WriteLine($"Next: {nextStudent}");

        Student registeredStudent = registrationQueue.Dequeue();
        Console.WriteLine($"Registered: {registeredStudent}");
        Console.WriteLine($"Students still waiting: {registrationQueue.Count}");

        if (registrationQueue.TryPeek(out Student? studentAtFront))
        {
            Console.WriteLine($"At the front: {studentAtFront}");
        }
        else
        {
            Console.WriteLine("No students are waiting.");
        }

        while (registrationQueue.TryDequeue(out Student? currentStudent))
        {
            Console.WriteLine($"Registering: {currentStudent}");
        }

        Console.WriteLine($"Finished with {registrationQueue.Count} student(s).");

        Student sara = new(204, "Sara Kim", 21, "Physics");
        registrationQueue.Enqueue(sara);

        Console.WriteLine($"Sara is queued: {registrationQueue.Contains(sara)}");

        Student[] waitingStudents = registrationQueue.ToArray();

        foreach (Student student in waitingStudents)
        {
            Console.WriteLine(student);
        }

        registrationQueue.Clear();
    }

    public static void Exercises()
    {
        Console.WriteLine("----- Queue<T> exercises -----");

        Queue<Student> queue = new();

        Console.WriteLine("1. Add five students:");
        queue.Enqueue(new Student(211, "Ana Lopez", 20, "Computer Science"));
        queue.Enqueue(new Student(212, "Luis Perez", 22, "Mathematics"));
        queue.Enqueue(new Student(213, "Sara Kim", 21, "Physics"));
        queue.Enqueue(new Student(214, "Omar Diaz", 23, "Engineering"));
        queue.Enqueue(new Student(215, "Mia Chen", 19, "Biology"));
        Console.WriteLine($"Students waiting: {queue.Count}");

        Console.WriteLine("2. Process the first two:");
        Console.WriteLine($"Processed: {queue.Dequeue()}");
        Console.WriteLine($"Processed: {queue.Dequeue()}");

        Console.WriteLine("3. Remaining students (ToArray):");
        foreach (Student student in queue.ToArray())
        {
            Console.WriteLine(student);
        }
        Console.WriteLine($"Still waiting after ToArray: {queue.Count}");

        Console.WriteLine("4. Empty the queue with TryDequeue:");
        while (queue.TryDequeue(out Student? student))
        {
            Console.WriteLine($"Processed: {student}");
        }
        Console.WriteLine($"Students waiting: {queue.Count}");
    }
}
