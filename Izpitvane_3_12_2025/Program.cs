using System;
using System.Collections.Generic;
using System.Linq;

namespace Izpitvane_3_12_2025
{
    class Program
    {
        static void Main(string[] args)
        {
            IStudentService studentService = new StudentService();
            StudentConsoleView view = new StudentConsoleView();
            StudentController controller = new StudentController(studentService, view);

            controller.Run();
        }
    }
}
