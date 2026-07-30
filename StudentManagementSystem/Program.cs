using System;

namespace StudentManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StudentManager manager = new StudentManager();

            bool exit = false;

            while (!exit)
            {
                Console.Clear();

                Console.WriteLine("===== Student Management System =====");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Add Instructor");
                Console.WriteLine("3. Add Course");
                Console.WriteLine("4. Enroll Student in Course");
                Console.WriteLine("5. Show All Students");
                Console.WriteLine("6. Show All Courses");
                Console.WriteLine("7. Show All Instructors");
                Console.WriteLine("8. Find Student");
                Console.WriteLine("9. Find Course");
                Console.WriteLine("10. Exit");

                Console.Write("\nEnter your choice: ");

                int choice = int.Parse(Console.ReadLine());

                Console.Clear();

                switch (choice)
                {
                    case 1:

                        Student student = new Student();

                        Console.Write("Student Id: ");
                        student.StudentId = int.Parse(Console.ReadLine());

                        Console.Write("Name: ");
                        student.Name = Console.ReadLine();

                        Console.Write("Age: ");
                        student.Age = int.Parse(Console.ReadLine());

                        if (manager.AddStudent(student))
                            Console.WriteLine("Student Added Successfully.");
                        else
                            Console.WriteLine("Student Already Exists.");

                        break;

                    case 2:

                        Instructor instructor = new Instructor();

                        Console.Write("Instructor Id: ");
                        instructor.InstructorId = int.Parse(Console.ReadLine());

                        Console.Write("Name: ");
                        instructor.Name = Console.ReadLine();

                        Console.Write("Specialization: ");
                        instructor.Specialization = Console.ReadLine();

                        if (manager.AddInstructor(instructor))
                            Console.WriteLine("Instructor Added Successfully.");
                        else
                            Console.WriteLine("Instructor Already Exists.");

                        break;

                    case 3:

                        if (manager.Instructors.Count == 0)
                        {
                            Console.WriteLine("Add Instructor First.");
                            break;
                        }

                        Console.WriteLine("Available Instructors:");

                        foreach (var item in manager.Instructors)
                        {
                            Console.WriteLine(item.printDetails());
                        }

                        Course course = new Course();

                        Console.Write("Course Id: ");
                        course.CourseId = int.Parse(Console.ReadLine());

                        Console.Write("Course Title: ");
                        course.Title = Console.ReadLine();

                        Console.Write("Instructor Id: ");
                        int instructorId = int.Parse(Console.ReadLine());

                        course.Instructor = manager.FindInstructor(instructorId);

                        if (course.Instructor == null)
                        {
                            Console.WriteLine("Instructor Not Found.");
                            break;
                        }

                        if (manager.AddCourse(course))
                            Console.WriteLine("Course Added Successfully.");
                        else
                            Console.WriteLine("Course Already Exists.");

                        break;

                    case 4:

                        Console.Write("Student Id: ");
                        int studentId = int.Parse(Console.ReadLine());

                        Console.Write("Course Id: ");
                        int courseId = int.Parse(Console.ReadLine());

                        if (manager.EnrollStudentInCourse(studentId, courseId))
                            Console.WriteLine("Student Enrolled Successfully.");
                        else
                            Console.WriteLine("Enrollment Failed.");

                        break;

                    case 5:

                        foreach (var s in manager.Students)
                        {
                            Console.WriteLine(s.PrintDetails());
                        }

                        break;

                    case 6:

                        foreach (var c in manager.Courses)
                        {
                            Console.WriteLine(c.PrintDetails());
                        }

                        break;

                    case 7:

                        foreach (var i in manager.Instructors)
                        {
                            Console.WriteLine(i.printDetails());
                        }

                        break;

                    case 8:

                        Console.Write("Enter Student Id: ");
                        int id = int.Parse(Console.ReadLine());

                        Student foundStudent = manager.FindStudent(id);

                        if (foundStudent != null)
                            Console.WriteLine(foundStudent.PrintDetails());
                        else
                            Console.WriteLine("Student Not Found.");

                        break;

                    case 9:

                        Console.Write("Enter Course Id: ");
                        int cid = int.Parse(Console.ReadLine());

                        Course foundCourse = manager.FindCourse(cid);

                        if (foundCourse != null)
                            Console.WriteLine(foundCourse.PrintDetails());
                        else
                            Console.WriteLine("Course Not Found.");

                        break;

                    case 10:

                        exit = true;
                        break;

                    default:

                        Console.WriteLine("Invalid Choice.");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nPress Any Key To Continue...");
                    Console.ReadKey();
                }
            }
        }
    }
}