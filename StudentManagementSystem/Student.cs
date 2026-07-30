using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem
{
    internal class Student
    {
        public  int StudentId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        public List<Course> Courses { get; set; } = new();
        public bool Enroll(Course course)
        {
            if (Courses.Any(c => c.CourseId == course.CourseId))
                return false;

            Courses.Add(course);
            return true;
        }

        public string PrintDetails()
        {
            return $"ID : {StudentId}  Name : {Name} Age : {Age}";
        }
    
}

