using System;
using System.Collections.Generic;
using System.Linq;
using Models;

public class StudentService : Data, IStudentService
{
    private List<Student> students;

    public StudentService()
    {
        students = new List<Student>();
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
        this.students.Add(student);
    }

    public List<Student> GetAllStudents()
    {
        return students;
    }
    public List<Student> GetStudentsById(int id)
    {
        var student = students.SingleOrDefault(s => s.Id == id);

    if (students == null)
        throw new Exception($"Id={id} bo'lgan student topilmadi");

    return students;
    }
    
    public void Add(Student student)
    {
        if (string.IsNullOrWhiteSpace(student.Name))
        {
            throw new ArgumentException("Student name cannot be empty.");
        }
        if (string.IsNullOrWhiteSpace(student.Id.ToString()))
        {
            throw new ArgumentException("Student ID cannot be empty.");
        }
        this.students.Add(student);
    }

    public void AddMany(List<Student> students)
    {
        if (students == null || students.Count == 0)
        {
            throw new ArgumentException("Student list cannot be empty.");
        }
        foreach (var student in students)
        {
            Add(student);
        }
    }
}
