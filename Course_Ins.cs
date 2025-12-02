using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_01.Models
{
    internal class Course_Ins
    {
        public int Ins_Id { get; set; }

        public int Course_Id { get; set; }

        public int evaluate { get; set; }

        public Course? Courses { get; set; }
        public Instractor? Instractors { get; set; }

    }
}
