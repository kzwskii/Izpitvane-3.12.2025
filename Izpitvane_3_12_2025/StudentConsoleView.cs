using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Izpitvane_3_12_2025
{
    public class StudentConsoleView
    {
        public void ShowMenu()
        {
            Console.WriteLine("1: Add Student");
            Console.WriteLine("2: List Students");
            Console.WriteLine("3: Show Best Student");
            Console.WriteLine("4: Exit");
        }

        public string GetUserOption()
        {
            return Console.ReadLine();
        }

        public void PromptForStudentDetails()
        {
            Console.WriteLine("Student details:");
        }

        public string GetStudentName()
        {
            Console.Write("Name: ");
            return Console.ReadLine();
        }

        public double GetStudentGrade()
        {
            Console.Write("Grade: ");
            return double.Parse(Console.ReadLine());
        }

        public void ShowStudentAdded(string name, double grade)
        {
            Console.WriteLine($"Student {name} with grade {grade} added.");
        }

        public void ShowStudentList(IEnumerable<Student> students)
        {
            Console.WriteLine("Student List:");
            foreach (var student in students)
            {
                Console.WriteLine($"{student.Name} -> {student.Grade}");
            }
        }

        public void ShowBestStudent(Student? student)
        {
            if (student != null)
            {
                Console.WriteLine($"Best student: {student.Name} -> {student.Grade}");
            }
            else
            {
                Console.WriteLine("No students found.");
            }
        }

        public void ShowError(string message)
        {
            Console.WriteLine($"Error: {message}");
        }
    }
}
