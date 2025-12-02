using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_01.Models
{
    internal class Student
    {
        public int Id { get; set; }

        [Required]
        public string? Fname { get; set; }

        public string? Lname { get; set; }

        public string Address { get; set; }
        [Range(20,50)]
        public int Age { get; set; }

        public int Dept_id { get; set; }

        public Department StudentDepartment { get; set; }

        public ICollection<Stud_Course> StudentCourses { get; set; } = new HashSet<Stud_Course>();

    }
}
