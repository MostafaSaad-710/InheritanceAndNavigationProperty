using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceExample.Models
{
    internal abstract class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public String Email { get; set; }
        public String Address { get; set; }
    }
}
