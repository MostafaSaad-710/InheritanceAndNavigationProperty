using demo.Context;
using demo.NewFolder;
using Microsoft.EntityFrameworkCore;
using System;

namespace demo
{
    internal class Program
    {
        static void Main()
        {
            using  DBContext context = new DBContext();

            #region Laoding Navigation Property

            ////var department = new List<Department>()
            ////{
            ////    new Department() { Name = "HR" },
            ////    new Department() { Name = "PR" },
            ////    new Department() { Name = "IT" }
            ////};

            ////var employees = new List<Employee>()
            ////{
            ////    new Employee() { Name = "Ahmed Ali", Address = "Cairo", Age = 29, Salary = 12000, DeptId = 100 },
            ////    new Employee() { Name = "Omar Ali", Address = "Giza", Age = 32, Salary = 15000, DeptId = 100 },
            ////    new Employee() { Name = "Mona Ali", Address = "Cairo", Age = 25, Salary = 13000, DeptId = 100 },
            ////    new Employee() { Name = "Ahmed Khaled", Address = "Nasr City", Age = 30, Salary = 17000, DeptId = 200 },
            ////    new Employee() { Name = "Mariam Ahmed", Address = "Alex", Age = 24, Salary = 10000, DeptId = 200 },
            ////    new Employee() { Name = "Maha Ahmed", Address = "Alex", Age = 25, Salary = 14000, DeptId = 300 },
            ////    new Employee() { Name = "Mohamed Ali", Address = "Cairo", Age = 33, Salary = 18000, DeptId = 100 },
            ////};

            ////context.Departments.AddRange(department);
            ////context.Employees.AddRange(employees);
            ////context.SaveChanges();

            ////var employee = context.Employees.FirstOrDefault(E => E.Id == 10);

            ////Console.WriteLine( employee?.Id ?? 0);
            ////Console.WriteLine(employee?.Name ?? "NA");
            ////Console.WriteLine(employee?.Salary ?? 0.0f);
            ////Console.WriteLine(employee?.Address ?? "NA");
            ////Console.WriteLine(employee?.HiringDate ?? DateTime.Now);
            ////Console.WriteLine(employee?.DeptId ?? 0);
            ////Console.WriteLine(employee?.WorkFor?.Name ?? "NA");

            ////var department = context.Departments.FirstOrDefault(D => D.Id == 100);

            ////Console.WriteLine(department.Name);

            ////foreach (var item in department.Employees)
            ////{
            ////    Console.WriteLine(item.Name);
            ////}

            //// NOTE: EF Core Don't Loading Any Navigational Property

            //// EF Core Loading Navigational Property
            //// 1. Explicit Loading
            //// 2. Eager Loading
            //// 3. Lazy Loading



            //#region 1. Explicit Loading
            ////// 1. Explicit Loading

            ////var employee = context.Employees.FirstOrDefault(E => E.Id == 10);
            ////context.Entry(employee).Reference(E => E.WorkFor).Load();

            ////Console.WriteLine(employee?.Id ?? 0);
            ////Console.WriteLine(employee?.Name ?? "NA");
            ////Console.WriteLine(employee?.Salary ?? 0.0f);
            ////Console.WriteLine(employee?.Address ?? "NA");
            ////Console.WriteLine(employee?.HiringDate ?? DateTime.Now);
            ////Console.WriteLine(employee?.DeptId ?? 0);
            ////Console.WriteLine(employee?.WorkFor?.Name ?? "NA"); 
            //#endregion

            //#region 2. Eager Loading
            ////var employee = context.Employees.Include(E => E.WorkFor).FirstOrDefault(E => E.Id == 10);

            ////Console.WriteLine(employee?.Id ?? 0);
            ////Console.WriteLine(employee?.Name ?? "NA");
            ////Console.WriteLine(employee?.Salary ?? 0.0f);
            ////Console.WriteLine(employee?.Address ?? "NA");
            ////Console.WriteLine(employee?.HiringDate ?? DateTime.Now);
            ////Console.WriteLine(employee?.DeptId ?? 0);
            ////Console.WriteLine(employee?.WorkFor?.Name ?? "NA"); 
            //#endregion

            //#region 3. Lazy Loading


            ////var employee = context.Employees.FirstOrDefault(E => E.Id == 10);

            ////Console.WriteLine(employee?.Id ?? 0);
            ////Console.WriteLine(employee?.Name ?? "NA");
            ////Console.WriteLine(employee?.Salary ?? 0.0f);
            ////Console.WriteLine(employee?.Address ?? "NA");
            ////Console.WriteLine(employee?.HiringDate ?? DateTime.Now);
            ////Console.WriteLine(employee?.DeptId ?? 0);
            ////Console.WriteLine(employee?.WorkFor?.Name ?? "NA"); 

            //#endregion 
            #endregion

            #region Join Operation - Join
            //// Fluent Syntax
            //var result = context.Employees.Join(context.Departments, E => E.DeptId, D => D.Id, (E, D) => new
            //{
            //    EmpId = E.Id,
            //    EmpName = E.Name,
            //    DeptId = D.Id,
            //    DeptName = D.Name
            //}).Where( E => E.EmpName == "HR");

            //// Query Expretion  

            //result = from E in context.Employees
            //         join D in context.Departments
            //         on E.DeptId equals D.Id
            //         where D.Name == "HR"
            //         select new
            //         {
            //             EmpId = E.Id,
            //             EmpName = E.Name,
            //             DeptId = D.Id,
            //             DeptName = D.Name
            //         };

            //foreach (var item in result)
            //{
            //    Console.WriteLine( item);
            //} 
            #endregion

            #region Tracking vs NoTracking
            //// Tracking vs NoTracking
            //// Tracking


            //var result = context.Employees.AsNoTracking().FirstOrDefault(E => E.Id == 10);

            //Console.WriteLine(context.Entry(result).State); // Unchanged

            //result.Name = "Ali"; // Local

            //Console.WriteLine(context.Entry(result).State); // Modified

            //Console.WriteLine(result.Name);

            //context.SaveChanges(); // Remotly 
            #endregion

            #region Remote Vs Local
            ////Remotly
            //context.Employees.Any();
            //context.Employees.Any();
            //context.Employees.Any();
            //context.Employees.Any();
            //context.Employees.Any();
            //context.Employees.Any();
            //context.Employees.Any();
            //context.Employees.Any();
            //context.Employees.Any();
            //context.Employees.Any();
            //context.Employees.Any();
            //context.Employees.Any();

            //// Local
            //context.Employees.Load();

            //context.Employees.Local.Any();
            //context.Employees.Local.Any();
            //context.Employees.Local.Any();
            //context.Employees.Local.Any();
            //context.Employees.Local.Any();
            //context.Employees.Local.Any();
            //context.Employees.Local.Any();
            //context.Employees.Local.Any();
            //context.Employees.Local.Any();
            //context.Employees.Local.Any(); 
            //context.Employees.Local.Any();
            //context.Employees.Local.Any(); 

            #endregion

             


        }
    }
}
