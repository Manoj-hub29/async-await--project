using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Marks { get; set; }
}

class Program
{
    static async Task Main()
    {
        Console.WriteLine("Loading students...");

        List<Student> students = await GetStudentsAsync();

        Console.WriteLine("Students Loaded:");

        foreach (var s in students)
        {
            Console.WriteLine($"{s.Id} - {s.Name} - {s.Marks}");
        }
    }

    static async Task<List<Student>> GetStudentsAsync()
    {
        await Task.Delay(3000);

        return new List<Student>
        {
            new Student { Id = 1, Name = "Ali", Marks = 85 },
            new Student { Id = 2, Name = "Sara", Marks = 90 }
        };
    }
}

