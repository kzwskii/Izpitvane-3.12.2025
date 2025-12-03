using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Izpitvane_3_12_2025
{
    public class StudentController
    {
        private readonly IStudentService _studentService;
        private readonly StudentConsoleView _view;

        public StudentController(IStudentService studentService, StudentConsoleView view)
        {
            _studentService = studentService;
            _view = view;
        }

        public void Run()
        {
            while (true)
            {
                _view.ShowMenu();
                var option = _view.GetUserOption();

                if (option == "1")
                {
                    _view.PromptForStudentDetails();
                    var name = _view.GetStudentName();
                    var grade = _view.GetStudentGrade();
                    try
                    {
                        _studentService.AddStudent(name, grade);
                        _view.ShowStudentAdded(name, grade);
                    }
                    catch (ArgumentException ex)
                    {
                        _view.ShowError(ex.Message);
                    }
                }
                else if (option == "2")
                {
                    var students = _studentService.GetAllStudents();
                    _view.ShowStudentList(students);
                }
                else if (option == "3")
                {
                    var bestStudent = _studentService.GetBestStudent();
                    _view.ShowBestStudent(bestStudent);
                }
                else if (option == "4")
                {
                    return;
                }
            }
        }
    }
}
