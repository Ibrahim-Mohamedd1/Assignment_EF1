using MappingInhertance.Data.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MappingInhertance.Data
{
    internal class MyCompanyContext : DbContext
    {
        public MyCompanyContext()
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=Bemixz\\MSSQLSERVER01; Database=InheritanceCompany; Trusted_Connection=True; TrustServerCertificate=True");
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region TPH
            //modelBuilder.Entity<FullTimeEmployee>().HasBaseType(typeof(Employee));
            //modelBuilder.Entity<PartTimeEmployee>().HasBaseType(typeof(Employee));



            //modelBuilder.Entity<Employee>().HasDiscriminator<string>("Employee")
            //                               .HasValue<FullTimeEmployee>("FTE")
            //                               .HasValue<PartTimeEmployee>("PTE");
            #endregion

            modelBuilder.Entity<FullTimeEmployee>().ToTable("FullTimeEmployee");
            modelBuilder.Entity<PartTimeEmployee>().ToTable("PartTimeEmployee");
        }

        #region TPCT
        //public DbSet<FullTimeEmployee> FullTImeEmployees { get; set; }
        //public DbSet<PartTimeEmployee> PartTimeEmployees { get; set; } 
        #endregion
        #region TPH
        //public DbSet<Employee> Employees {  get; set; }
        ////public DbSet<FullTimeEmployee> FullTImeEmployees { get; set; }
        ////public DbSet<PartTimeEmployee> PartTimeEmployees { get; set; } 
        #endregion
        #region TPT
        public DbSet<Employee> Employees { get; set; }
        public DbSet<FullTimeEmployee> FullTimeEmployees { get; set; }
        public DbSet<PartTimeEmployee> PartTimeEmployees { get; set; }
        #endregion
    }
}
