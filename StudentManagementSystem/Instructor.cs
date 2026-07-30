using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem
{
    internal class Instructor
    {
        public int InstructorId { get; set; }

        public string Name { get; set; }

        public string Specialization { get; set; }
  
        public string printDetails()
        {
            return $"ID : {InstructorId} Name : {Name} Specialization : {Specialization}";
        }
    }
}
