using demo.NewFolder;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.Configration
{
    internal class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.Property(E => E.Id).UseIdentityColumn(seed: 10, increment: 10);

            builder.Property(E => E.Name)
                .HasColumnName("EmpName")
                .HasColumnType("varchar")
                .HasMaxLength(100);

            builder.Property(E => E.Salary)
                .HasColumnType("money");

            builder.Property(E => E.Address)
                .HasColumnType("varchar")
                .HasMaxLength(50);

            builder.HasOne(E => E.WorkFor)
                .WithMany(D => D.Employees)
                .HasForeignKey(E => E.DeptId);
        }
    }
}
