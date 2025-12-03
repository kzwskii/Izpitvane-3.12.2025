
using System;
using NUnit.Framework;

[Test]
public class StudentServiceTests
{
    private IStudentService _studentService;

    [TestInitialize]
    public void Setup()
    {
        _studentService = new StudentService();
    }

    [TestMethod]
    public void AddStudent_ValidData_AddsStudentToList()
    {
        _studentService.AddStudent("Ivan", 5.50);
        var students = _studentService.GetAllStudents();
        Assert.AreEqual(1, students.Count);
        Assert.AreEqual("Ivan", students.First().Name);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AddStudent_DuplicateName_ThrowsArgumentException()
    {
        _studentService.AddStudent("Ivan", 4.50);
        _studentService.AddStudent("Ivan", 5.00);
    }

    [TestMethod]
    public void GetBestStudent_EmptyCollection_ReturnsNull()
    {
        var bestStudent = _studentService.GetBestStudent();
        Assert.IsNull(bestStudent);
    }

    [TestMethod]
    public void GetBestStudent_ReturnsStudentWithHighestGrade()
    {
        _studentService.AddStudent("Ivan", 5.50);
        _studentService.AddStudent("Maria", 5.80);
        _studentService.AddStudent("Petar", 4.20);

        var bestStudent = _studentService.GetBestStudent();
        Assert.AreEqual("Maria", bestStudent.Name);
        Assert.AreEqual(5.80, bestStudent.Grade);
    }

    [TestMethod]
    public void GetAverageGrade_NoStudents_ReturnsZero()
    {
        var average = _studentService.GetAverageGrade();
        Assert.AreEqual(0, average);
    }

    [TestMethod]
    public void GetAverageGrade_ReturnsCorrectAverage()
    {
        _studentService.AddStudent("Ivan", 5.50);
        _studentService.AddStudent("Maria", 5.80);
        var average = _studentService.GetAverageGrade();
        Assert.AreEqual(5.65, average, 0.01);
    }
}
