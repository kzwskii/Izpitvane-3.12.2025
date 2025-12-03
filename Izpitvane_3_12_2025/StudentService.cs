using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Izpitvane_3_12_2025
{
    public class StudentService : IStudentService
    {
        private List<Student> students = new List<Student>();

        public void AddStudent(string name, double grade)
        {
            if (students.Any(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ArgumentException("Uchenik sus sushtoto ime sushtestvuva.");
            }

            if (grade < 2.0 || grade > 6.0)
            {
                throw new ArgumentException("Ocenka trqbva da e mejdu 2 i 6.");
            }

            students.Add(new Student(name, grade));
        }

        public IReadOnlyCollection<Student> GetAllStudents()
        {
            return students.AsReadOnly();
        }

        public Student? GetBestStudent()
        {
            return students.OrderByDescending(s => s.Grade).FirstOrDefault();
        }

        public double GetAverageGrade()
        {
            if (students.Count == 0) return 0;
            return students.Average(s => s.Grade);
        }
    }
}
