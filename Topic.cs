using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_01.Models
{
    internal class Topic
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public Course? CourseTopic { get; set; }
    }
}
