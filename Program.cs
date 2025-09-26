using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace SchoolApp.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Grade { get; set; } = string.Empty;
    }


    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer
            ("Server=DESKTOP-MGVEJPQ\\SQLEXPRESS;Database=StudentDB;User ID=yakup;Password=yeni123;TrustServerCertificate=True");

        }
    }

    class Program
    {
        static async Task Main()
        {
            using var context = new AppDbContext();
            await context.Database.EnsureCreatedAsync();

            while (true)
            {
                Console.WriteLine("\n--- Student Management ---");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. List Students");
                Console.WriteLine("3. Update Student");
                Console.WriteLine("4. Delete Student");
                Console.WriteLine("5. Exit");
                Console.Write("Choose: ");
                var choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("Name: ");
                    var name = Console.ReadLine();
                    Console.Write("Age: ");
                    int age = int.Parse(Console.ReadLine());
                    Console.Write("Grade: ");
                    var grade = Console.ReadLine();

                    var student = new Student { Name = name, Age = age, Grade = grade };
                    await context.Students.AddAsync(student);
                    await context.SaveChangesAsync();
                    Console.WriteLine("Student added!");
                }
                else if (choice == "2")
                {
                    var students = await context.Students.ToListAsync();
                    foreach (var s in students)
                        Console.WriteLine($"{s.Id} - {s.Name} ({s.Age} y/o, Grade: {s.Grade})");
                }
                else if (choice == "3")
                {
                    Console.Write("Enter Student Id to update: ");
                    int id = int.Parse(Console.ReadLine());
                    var student = await context.Students.FindAsync(id);
                    if (student != null)
                    {
                        Console.Write("New Name: ");
                        student.Name = Console.ReadLine();
                        Console.Write("New Age: ");
                        student.Age = int.Parse(Console.ReadLine());
                        Console.Write("New Grade: ");
                        student.Grade = Console.ReadLine();

                        await context.SaveChangesAsync();
                        Console.WriteLine("Student updated!");
                    }
                }
                else if (choice == "4")
                {
                    Console.Write("Enter Student Id to delete: ");
                    int id = int.Parse(Console.ReadLine());
                    var student = await context.Students.FindAsync(id);
                    if (student != null)
                    {
                        context.Students.Remove(student);
                        await context.SaveChangesAsync();
                        Console.WriteLine("Student deleted!");
                    }
                }
                else if (choice == "5")
                    break;
            }
        }
    }


}