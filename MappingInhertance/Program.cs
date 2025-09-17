using MappingInhertance.Data;
using MappingInhertance.Data.Models;

namespace MappingInhertance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //using MyCompanyContext myCompanycontext = new MyCompanyContext();

            //var emp01 = new FullTimeEmployee()
            //{
            //    Name = "Rana",
            //    Age = 20,
            //    Address = "MAnsoura",
            //    Salary = 3000,
            //    StartDate = DateTime.Now,
            //};

            //var emp02 = new PartTimeEmployee()
            //{
            //    Name = "Mai",
            //    Age = 30,
            //    Address = "Giza",
            //    CountOfHrs = 15,
            //    HourRate=250
            //};



            //myCompanycontext.Employees.Add(emp01);
            //myCompanycontext.Employees.Add(emp02);

            //myCompanycontext.SaveChanges();


            #region TPCT Retrives
            //var fullTimeEmployee = myCompanycontext.FullTImeEmployees.ToList().FirstOrDefault();

            //if (fullTimeEmployee is not null) 
            //{
            //    Console.WriteLine(fullTimeEmployee.Name);
            //} 
            #endregion
            #region TPH Retrives
            //var res = myCompanycontext.Employees.ToList();
            //if (res is not null)
            //{
            //    foreach (var item in res.OfType<FullTimeEmployee>())
            //    {
            //        Console.WriteLine($"{item.Name} ");
            //    }
            //} 
            #endregion
            #region TPT Retrives
            //var res = myCompanycontext.FullTimeEmployees.ToList();
            //if (res is not null)
            //{
            //    foreach (var item in res.OfType<FullTimeEmployee>())
            //    {
            //        Console.WriteLine($"{item.Name} , {item.Salary} ");
            //    }
            //    //foreach (var item in res.OfType<PartTimeEmployee>())
            //    //{
            //    //    Console.WriteLine($"{item.Name} ");
            //    //}
            //} 
            #endregion


        }
    }
}
