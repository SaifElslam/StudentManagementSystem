using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem
{
    internal class Course
    {
        public int CourseId { get; set; }

        public string Title { get; set; }

        public Instructor Instructor { get; set; }

        public string PrintDetails()
        {
            return $"{CourseId} - {Title} - {Instructor?.Name}";
        }
    }
}
