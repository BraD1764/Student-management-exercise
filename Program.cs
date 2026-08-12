using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentManagementExercise
{
    class Student
    {
        public string Name { get; set; }
        public int Marks { get; set; }
        public int Age { get; set; }
        public string Course { get; set; }
    }

    class Program
    {
        static List<Student> students = new List<Student>();

        static void Main(string[] args)
        {
            Console.WriteLine("=== STUDENT MANAGEMENT SYSTEM ===\n");

            // Get student details from user
            CaptureStudents();

            // Show the main menu
            DisplayMenu();
        }

        // Get student information from the user
        static void CaptureStudents()
        {
            Console.Write("How many students would you like to enter? ");
            if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
            {
                Console.WriteLine("Invalid input. Please enter a positive number.");
                return;
            }

            for (int i = 1; i <= count; i++)
            {
                Console.WriteLine($"\nStudent {i}");
                Console.WriteLine("-----------------");

                Student student = new Student();

                Console.Write("Enter Name: ");
                student.Name = Console.ReadLine();

                // Get and validate age
                Console.Write("Enter Age: ");
                int age;
                while (!int.TryParse(Console.ReadLine(), out age) || age <= 0)
                {
                    Console.Write("Invalid age. Please enter a positive number: ");
                }
                student.Age = age;

                Console.Write("Enter Course: ");
                student.Course = Console.ReadLine();

                // Get and validate marks (0-100)
                Console.Write("Enter Marks: ");
                int marks;
                while (!int.TryParse(Console.ReadLine(), out marks) || marks < 0 || marks > 100)
                {
                    Console.Write("Invalid marks. Please enter a number between 0 and 100: ");
                }
                student.Marks = marks;

                students.Add(student);
            }

            Console.WriteLine($"\nSuccessfully added {students.Count} students!\n");
        }

        // Display and handle the main menu
        static void DisplayMenu()
        {
            int choice;

            do
            {
                Console.WriteLine("\n+----------------------------------------+");
                Console.WriteLine("|            STUDENT MENU                |");
                Console.WriteLine("+----------------------------------------+");
                Console.WriteLine("| 1.  Display all students               |");
                Console.WriteLine("| 2.  Display student names              |");
                Console.WriteLine("| 3.  Display students who passed        |");
                Console.WriteLine("| 4.  Display students who failed        |");
                Console.WriteLine("| 5.  Display ordered by marks           |");
                Console.WriteLine("| 6.  Display ordered by name            |");
                Console.WriteLine("| 7.  Display highest mark               |");
                Console.WriteLine("| 8. Display lowest mark                |");
                Console.WriteLine("| 9. Display average mark               |");
                Console.WriteLine("| 10. Count students                     |");
                Console.WriteLine("| 11. Find student by name               |");
                Console.WriteLine("| 12. Display top 3 students             |");
                Console.WriteLine("| 13. Group by course                    |");
                Console.WriteLine("| 14. Exit                               |");
                Console.WriteLine("+----------------------------------------+");

                Console.Write("\nEnter your choice: ");
                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    continue;
                }

                Console.WriteLine();
                switch (choice)
                {
                    case 1: DisplayAllStudents(); break;
                    case 2: DisplayStudentNames(); break;
                    case 3: DisplayPassedStudents(); break;
                    case 4: DisplayFailedStudents(); break;
                    case 7: DisplayOrderedByMarks(); break;
                    case 8: DisplayOrderedByName(); break;
                    case 9: DisplayHighestMark(); break;
                    case 10: DisplayLowestMark(); break;
                    case 11: DisplayAverageMark(); break;
                    case 12: CountStudents(); break;
                    case 13: FindStudentByName(); break;
                    case 14: DisplayTop3Students(); break;
                    case 15: DisplayGroupedByCourse(); break;
                    case 16: Console.WriteLine("Goodbye!"); break;
                    default: Console.WriteLine("Invalid option. Please try again."); break;
                }

                if (choice != 16)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }

            } while (choice != 16);
        }

        // Show all students
        static void DisplayAllStudents()
        {
            if (!students.Any())
            {
                Console.WriteLine("No students found.");
                return;
            }

            Console.WriteLine("ALL STUDENTS");
            Console.WriteLine("----------------------------------------");
            foreach (var student in students)
            {
                Console.WriteLine($"Name: {student.Name}, Age: {student.Age}, Course: {student.Course}, Marks: {student.Marks}");
            }
        }

        // Show only student names
        static void DisplayStudentNames()
        {
            if (!students.Any())
            {
                Console.WriteLine("No students found.");
                return;
            }

            Console.WriteLine("STUDENT NAMES");
            Console.WriteLine("----------------------------------------");
            var names = students.Select(s => s.Name);
            foreach (var name in names)
            {
                Console.WriteLine(name);
            }
        }

        // Show students who passed (marks >= 40)
        static void DisplayPassedStudents()
        {
            if (!students.Any())
            {
                Console.WriteLine("No students found.");
                return;
            }

            var passed = students.Where(s => s.Marks >= 40);
            if (!passed.Any())
            {
                Console.WriteLine("No students passed.");
                return;
            }

            Console.WriteLine("STUDENTS WHO PASSED");
            Console.WriteLine("----------------------------------------");
            foreach (var student in passed)
            {
                Console.WriteLine($"Name: {student.Name}, Marks: {student.Marks}");
            }
        }

        // Show students who failed (marks < 40)
        static void DisplayFailedStudents()
        {
            if (!students.Any())
            {
                Console.WriteLine("No students found.");
                return;
            }

            var failed = students.Where(s => s.Marks < 40);
            if (!failed.Any())
            {
                Console.WriteLine("No students failed.");
                return;
            }

            Console.WriteLine("STUDENTS WHO FAILED");
            Console.WriteLine("----------------------------------------");
            foreach (var student in failed)
            {
                Console.WriteLine($"Name: {student.Name}, Marks: {student.Marks}");
            }
        }

        // Show students sorted by marks (highest first)
        static void DisplayOrderedByMarks()
        {
            if (!students.Any())
            {
                Console.WriteLine("No students found.");
                return;
            }

            Console.WriteLine("STUDENTS ORDERED BY MARKS (Descending)");
            Console.WriteLine("----------------------------------------");
            var ordered = students.OrderByDescending(s => s.Marks);
            foreach (var student in ordered)
            {
                Console.WriteLine($"Name: {student.Name}, Marks: {student.Marks}");
            }
        }

        // Show students sorted by name (alphabetical)
        static void DisplayOrderedByName()
        {
            if (!students.Any())
            {
                Console.WriteLine("No students found.");
                return;
            }

            Console.WriteLine("STUDENTS ORDERED BY NAME");
            Console.WriteLine("----------------------------------------");
            var ordered = students.OrderBy(s => s.Name);
            foreach (var student in ordered)
            {
                Console.WriteLine($"Name: {student.Name}, Marks: {student.Marks}");
            }
        }

        // Show the highest mark and who achieved it
        static void DisplayHighestMark()
        {
            if (!students.Any())
            {
                Console.WriteLine("No students found.");
                return;
            }

            var highest = students.Max(s => s.Marks);
            var topStudents = students.Where(s => s.Marks == highest);
            Console.WriteLine($"HIGHEST MARK: {highest}");
            Console.WriteLine("Students with highest mark:");
            foreach (var student in topStudents)
            {
                Console.WriteLine($"  {student.Name} - {student.Course}");
            }
        }

        // Show the lowest mark and who achieved it
        static void DisplayLowestMark()
        {
            if (!students.Any())
            {
                Console.WriteLine("No students found.");
                return;
            }

            var lowest = students.Min(s => s.Marks);
            var lowStudents = students.Where(s => s.Marks == lowest);
            Console.WriteLine($"LOWEST MARK: {lowest}");
            Console.WriteLine("Students with lowest mark:");
            foreach (var student in lowStudents)
            {
                Console.WriteLine($"  {student.Name} - {student.Course}");
            }
        }

        // Calculate and show the average mark
        static void DisplayAverageMark()
        {
            if (!students.Any())
            {
                Console.WriteLine("No students found.");
                return;
            }

            var average = students.Average(s => s.Marks);
            Console.WriteLine($"AVERAGE MARK: {average:F2}");
        }

        // Count total students
        static void CountStudents()
        {
            Console.WriteLine($"TOTAL STUDENTS: {students.Count}");
        }

        // Search for a student by name
        static void FindStudentByName()
        {
            if (!students.Any())
            {
                Console.WriteLine("No students found.");
                return;
            }

            Console.Write("Enter student name to search: ");
            string name = Console.ReadLine();

            var found = students.Where(s => s.Name.ToLower().Contains(name.ToLower()));
            if (!found.Any())
            {
                Console.WriteLine($"No student found with name containing '{name}'.");
                return;
            }

            Console.WriteLine($"STUDENTS FOUND (containing '{name}')");
            Console.WriteLine("----------------------------------------");
            foreach (var student in found)
            {
                Console.WriteLine($"Name: {student.Name}, Age: {student.Age}, Course: {student.Course}, Marks: {student.Marks}");
            }
        }

        // Show the top 3 students by marks
        static void DisplayTop3Students()
        {
            if (!students.Any())
            {
                Console.WriteLine("No students found.");
                return;
            }

            Console.WriteLine("TOP 3 STUDENTS");
            Console.WriteLine("----------------------------------------");
            var top3 = students.OrderByDescending(s => s.Marks).Take(3);
            int rank = 1;
            foreach (var student in top3)
            {
                Console.WriteLine($"#{rank}: {student.Name} - {student.Marks} marks ({student.Course})");
                rank++;
            }
        }

        // Group students by course and display
        static void DisplayGroupedByCourse()
        {
            if (!students.Any())
            {
                Console.WriteLine("No students found.");
                return;
            }

            Console.WriteLine("STUDENTS GROUPED BY COURSE");
            Console.WriteLine("----------------------------------------");
            var groups = students.GroupBy(s => s.Course);
            foreach (var group in groups)
            {
                Console.WriteLine($"\n{group.Key} ({group.Count()} students)");
                Console.WriteLine("----------------------------------------");
                foreach (var student in group)
                {
                    Console.WriteLine($"  {student.Name} - {student.Marks} marks, Age: {student.Age}");
                }
            }
        }
    }
}
