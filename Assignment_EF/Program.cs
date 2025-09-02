using Assignment_EF.Data;
using Assignment_EF.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment_EF
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using ITIDbContext context = new ITIDbContext();

            context.Database.Migrate();
            context.Database.EnsureCreated();
            Console.WriteLine("Database created successfully!");

            context.Students.Add(new Student
            {
                FName = "Ali",
                LName = "Hassan",
                Address = "Cairo",
                Age = 22,
                Dep_Id = 1
            });

            context.SaveChanges();
            Console.WriteLine("Test data inserted!");
        }
    }
}
