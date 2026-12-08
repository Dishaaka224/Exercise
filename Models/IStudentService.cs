using System;
using System.Collections.Generic;

public interface IStudentService
{
    void AddStudent(Student student);
    List<Student> GetAllStudents();
}