# CollectionsApp

A C# console application (.NET 10) that practices the main generic collections in .NET with a `Student` model.

## What it covers

| Collection | Order rule | Used for |
|---|---|---|
| `List<T>` | Index order | Adding, inserting, searching, sorting and removing students |
| `Queue<T>` | FIFO (first in, first out) | A registration waiting line |
| `Stack<T>` | LIFO (last in, first out) | A history of recently viewed students |
| `Dictionary<TKey, TValue>` | Lookup by unique key | Finding students by ID |

Every part also uses the safe `Try...` methods (`TryPeek`, `TryDequeue`, `TryPop`, `TryAdd`, `TryGetValue`), so the program does not crash on an empty collection or a missing key.

## Project structure

```
Models/Student.cs     Student model
ListDemo.cs           List<T>
QueueDemo.cs          Queue<T>
StackDemo.cs          Stack<T>
DictionaryDemo.cs     Dictionary<TKey, TValue>
Program.cs            Runs all parts in order
```

Each demo class has two methods: `Run()` with the main examples and `Exercises()` with the solutions to the exercises.

## How to run

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/Perhovin/collections-app.git
cd collections-app
dotnet run
```
