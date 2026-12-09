using System;
using System.Collections.Generic;

public interface IStudentService
    {
        List<Student> GetAll();
        Student GetById(int id);
        void Add(Student student);
        void AddMany(IEnumerable<Student> students);
        void Update(Student student);
        void Remove(int id);
    }