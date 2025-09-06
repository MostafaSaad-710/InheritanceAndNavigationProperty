using DB_First.Data.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DB_First
{
    internal class Program
    {
        static void Main()
        {

            using AppDbContext context = new AppDbContext();

            //var Result = context.Categories.ToList();

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item.CategoryName);
            //}

            // Run SQL Query
            // 1. Select Statments : FromSqlRaw(), FromSqlInterpolated()


            //var Result = context.Categories.FromSqlRaw("Select * From Categories");
            //var Result = context.Products.FromSqlRaw("Select * From Products where UnitsInStock = 0");


            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item.ProductName );
            //}

            // 2. DML Statments [Update – Insert – Delete]: ExecuteSqlRaw(), ExecuteSqlInterpolated()

            //int Id = 1;
            //context.Database.ExecuteSqlRaw("Delete From Products Where ProductID = {0) " , Id);
        }
    }
}
