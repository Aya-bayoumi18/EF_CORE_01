using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_01.Models
{
    internal class Department
    {
        public int Id { get; set; }

        [Length(5,50)]
        public string? Name { get; set; }

        public int Ins_Id { get; set; }

        public DateTime Hiring_Date { get; set; }

        public int ManagerId { get; set; } // Fk

        [InverseProperty(nameof(Instractor.ManagedDepartment))]
        public Instractor Manager { get; set; } = null!;


        [InverseProperty(nameof(Instractor.InsDepartment))]
        public ICollection<Instractor> ContainInstractor { get; set; } = new HashSet<Instractor>();

        public ICollection<Student> Students { get; set; } = new HashSet<Student>();


    }
}
