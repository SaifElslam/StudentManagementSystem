using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem
{
    internal class StudentManager
    {
        public List<Student> Students = new();

        public List<Course> Courses = new();

        public List<Instructor> Instructors = new();



        public bool AddStudent(Student student)
        {
            if (Students.Any(s => s.StudentId == student.StudentId))
                return false;

            Students.Add(student);
            return true;
        }

        public bool AddCourse(Course course)
        {
            if (Courses.Any(c => c.CourseId == course.CourseId))
                return false;

            Courses.Add(course);
            return true;
        }

        public bool AddInstructor(Instructor instructor)
        {
            if (Instructors.Any(i => i.InstructorId == instructor.InstructorId))
                return false;

            Instructors.Add(instructor);
            return true;
        }

        public Student FindStudent(int studentId)
        {
            return Students.FirstOrDefault(s => s.StudentId == studentId);
        }

        public Course FindCourse (int courseId)
        {
            return Courses.FirstOrDefault(c=> c.CourseId==courseId);
        }
        public Instructor FindInstructor(int instructorId)
        {
             return Instructors.FirstOrDefault( I=> I.InstructorId == instructorId);    
        }
        public bool EnrollStudentInCourse(int studentId, int courseId)
        {
            Student student = FindStudent(studentId);

            Course course = FindCourse(courseId);

            if (student == null || course == null)
                return false;

            return student.Enroll(course);
        }
    }
}
