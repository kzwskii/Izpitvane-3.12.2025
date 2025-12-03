using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Izpitvane_3_12_2025
{
    public interface IStudentService
    {
        void AddStudent(string name, double grade);
        IReadOnlyCollection<Student> GetAllStudents();
        Student? GetBestStudent();
        double GetAverageGrade();
    }
}
