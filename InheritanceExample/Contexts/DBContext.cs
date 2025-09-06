using InheritanceExample.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceExample.Contexts
{
    internal class DBContext : DbContext
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PartTimeEmployee>().HasBaseType<Employee>();
            modelBuilder.Entity<FullTimeEmployee>().HasBaseType<Employee>();

            base.OnModelCreating(modelBuilder);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Code To Connect Database

            optionsBuilder.UseSqlServer("Server = . ; Database = Inheritance ; Trusted_Connection = True ; TrustServerCertificate = True ");
        }

        public DbSet<Employee> Employees { get; set; }
        //public DbSet<FullTimeEmployee> FullTimeEmployees { get; set; }
        //public DbSet<PartTimeEmployee> PartTimeEmployees { get; set; }

    }
}
