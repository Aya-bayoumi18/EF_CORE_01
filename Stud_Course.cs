using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_01.Models
{
    internal class Stud_Course
    {
        public int Stud_Id { get; set; }

        public int Course_Id { get; set; }
         
        public char Grade { get; set; }

        public Student Student { get; set; } = null!;

        public Course Course { get; set; } = null!;



    }
}
