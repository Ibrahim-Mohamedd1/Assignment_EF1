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

            //context.Database.Migrate();
            //context.Database.EnsureCreated();
            //Console.WriteLine("Database created successfully!");

            //context.Students.Add(new Student
            //{
            //    FName = "Ali",
            //    LName = "Hassan",
            //    Address = "Cairo",
            //    Age = 22,
            //    Dep_Id = 1
            //});

            //context.SaveChanges();
            //Console.WriteLine("Test data inserted!");



            #region Eager loading
            //var students = context.Students
            //    .Include(s => s.Department)       
            //    .ToList()

            //foreach (var s in students)
            //{
            //    Console.WriteLine($"{s.FName} {s.LName} → {s.Department.Name}");
            //}
            #endregion
            #region Explicit laoding
            //var student = context.Students.FirstOrDefault();
            //if (student != null)
            //{
            //    context.Entry(student)
            //        .Reference(s => s.Department)
            //        .Load();

            //    Console.WriteLine($"{student.FName} {student.LName} → {student.Department.Name}");
            //}
            #endregion
            #region Lazy loading
            //var student = context.Students.FirstOrDefault();
            //if (student != null)
            //{
            //    Console.WriteLine($"{student.FName} {student.LName} → {student.Department.Name}");
            //}
            #endregion
            #region Joins
            #region Simple join
            //var result = from s in context.Students
            //             join d in context.Departments
            //             on s.Dep_Id equals d.ID
            //             select new
            //             {
            //                 StudentName = s.FName + " " + s.LName,
            //                 DepartmentName = d.Name
            //             };

            //foreach (var r in result)
            //{
            //    Console.WriteLine($"{r.StudentName} → {r.DepartmentName}");
            //}

            #endregion
            #region Group Join
            //var result = from d in context.Departments
            //             join s in context.Students
            //             on d.ID equals s.Dep_Id into deptStudents
            //             select new
            //             {
            //                 DepartmentName = d.Name,
            //                 Students = deptStudents
            //             };

            //foreach (var r in result)
            //{
            //    Console.WriteLine($"Department: {r.DepartmentName}");

            //    foreach (var s in r.Students)
            //    {
            //        Console.WriteLine($"   Student: {s.FName} {s.LName}");
            //    }
            //}
            #endregion
            #endregion

        }
    }
}
