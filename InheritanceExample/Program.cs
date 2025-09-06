using InheritanceExample.Contexts;
using InheritanceExample.Models;
using System;

namespace InheritanceExample
{
    internal class Program
    {
        static void Main()
        {
            // 3 Ways to Generate Schema
            // 1. TPC  : Table Per Class
            // 2. TPH  : Table Per Hierarchy
            // 3. TPCC : Table Per Concert Class

            using DBContext context = new DBContext();

            //FullTimeEmployee fullTime01 = new FullTimeEmployee()
            //{
            //    Name = "Ahmed Ali",
            //    Address = "Cairo",
            //    Email = "AhmedAli@gmail.com",
            //    Salary = 2000
            //};

            //FullTimeEmployee fullTime02 = new FullTimeEmployee()
            //{
            //    Name = "Ahmed Khaled",
            //    Address = "Alex",
            //    Email = "AhmedKhaled@gmail.com",
            //    Salary = 15000
            //};

            //FullTimeEmployee fullTime03 = new FullTimeEmployee()
            //{
            //    Name = "Mariam Ali",
            //    Address = "Cairo",
            //    Email = "MariamAli@gmail.com",
            //    Salary = 2000
            //};



            //PartTimeEmployee PartTime01 = new PartTimeEmployee()
            //{
            //    Name = "Mohamed Ali",
            //    Address = "Cairo",
            //    Email = "MohamedAli@gmail.com",
            //    NumberOfSalary = 120,
            //    HoureRate = 200
            //};

            //PartTimeEmployee PartTime02 = new PartTimeEmployee()
            //{
            //    Name = "Maha Khaled",
            //    Address = "Alex",
            //    Email = "MahaKhaled@gmail.com",
            //    NumberOfSalary = 110,
            //    HoureRate = 300
            //};

            //PartTimeEmployee PartTime03 = new PartTimeEmployee()
            //{
            //    Name = "Mariam Ahmed",
            //    Address = "Cairo",
            //    Email = "MariamAhmed@gmail.com",
            //    NumberOfSalary = 100,
            //    HoureRate = 250
            //};


            //context.PartTimeEmployees.Add(PartTime01);
            //context.PartTimeEmployees.Add(PartTime02);
            //context.PartTimeEmployees.Add(PartTime03);

            //context.SaveChanges(); // Remotly

            //var result = context.Employees.OfType<FullTimeEmployee>();


            //foreach (var item in result)
            //{
            //    Console.WriteLine( item.Name);
            //}






        }
    }
}
