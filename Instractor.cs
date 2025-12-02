using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_01.Models
{
    internal class Instractor
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public decimal Bonus { get; set; }
        [Column("Salary" , TypeName = "decimal(10,3)") ]
        public decimal Salary { get; set; }

        public string? Address { get; set; }

        public decimal Hour_Rate { get; set; }

        public int Dep_Id { get; set; }

        [InverseProperty(nameof(Department.Manager))]
        public Department? ManagedDepartment { get; set; }


        [InverseProperty(nameof(Department.ContainInstractor))]
        public Department InsDepartment { get; set; } = null!;

        public ICollection<Course_Ins> TeachInstractor { get; set; } = new HashSet<Course_Ins>();
    }
}
