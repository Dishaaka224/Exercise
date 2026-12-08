using System;
using System.Collections.Generic;
using System.Linq;
using Models;

public class StudentService : Data, IStudentService
{
    private List<Student> student;

    public StudentService()
    {
        student = new List<Student>();
    }
    public void AddStudent(Student student)
    {
        if (string.IsNullOrWhiteSpace(student.Name))
        {
            throw new ArgumentException("Student name cannot be empty.");
        }
        if (string.IsNullOrWhiteSpace(student.Id.ToString()))
        {
            throw new ArgumentException("Student ID cannot be empty.");
        }
        this.student.Add(student);
    }

    public List<Student> GetAllStudents()
    {
        return student;
    }
    public List<Student> GetAllStudentsById(int id)
    {
        return student.Where(s => s.Id == id).ToList();
    }
}
