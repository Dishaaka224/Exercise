using System;
using System.Collections.Generic;
using System.Linq;

public class StudentService : IStudentService
{
    private List<Student> student;

    public StudentService()
    {
        student = new List<Student>();
    }
    public void AddStudent(Student student)
    {
        this.student.Add(student);
    }

    public List<Student> GetAllStudents()
    {
        return student;
    }
}