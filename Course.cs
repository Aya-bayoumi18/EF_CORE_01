using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_01.Models
{
    internal class Course
    {
        public int Id { get; set; }

        public double Duration { get; set; }
       
        public string? Name { get; set; }

        public string? Description { get; set; }

        public int Top_Id { get; set; }

        public ICollection<Topic> Topics { get; set; } = new HashSet<Topic>();

        public ICollection<Stud_Course> CoursesTaken { get; set; } = new HashSet<Stud_Course>();

        public ICollection<Course_Ins> InstractorCourse { get; set; } = new HashSet<Course_Ins>();

    }
}
