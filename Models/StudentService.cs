using System;
using System.Collections.Generic;
using System.Linq;

namespace Exercise
{
    public class StudentNotFoundException : Exception
    {
        public StudentNotFoundException(int id)
            : base($"Id={id} bo'lgan student topilmadi") { }
    }

    public class StudentService
    {
        private readonly List<Student> students = new();

        private static void Validate(Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));
            if (string.IsNullOrWhiteSpace(student.Name))
                throw new ArgumentException("Ism bo'sh bo'lishi mumkin emas");
            if (student.Age < 0 || student.Age > 120)
                throw new ArgumentException("Yosh noto'g'ri");
        }

        public List<Student> GetAll()
        {
            return students.ToList();
        }

        public Student GetById(int id)
        {
            var student = students.SingleOrDefault(s => s.Id == id);

            if (student == null)
                throw new StudentNotFoundException(id);

            return student;
        }

        public void Add(Student student)
        {
            Validate(student);

            if (students.Any(s => s.Id == student.Id))
                throw new ArgumentException($"Id={student.Id} bo'lgan student allaqachon mavjud");

            students.Add(student);
        }

        public void AddMany(IEnumerable<Student> newStudents)
        {
            if (newStudents == null)
                throw new ArgumentNullException(nameof(newStudents));

            var list = newStudents.ToList();

            foreach (var student in list)
                Validate(student);

            var duplicate = list.GroupBy(s => s.Id).FirstOrDefault(g => g.Count() > 1);
            if (duplicate != null)
                throw new ArgumentException($"Ro'yxatda Id={duplicate.Key} takrorlangan");

            var existing = list.FirstOrDefault(n => students.Any(s => s.Id == n.Id));
            if (existing != null)
                throw new ArgumentException($"Id={existing.Id} bo'lgan student allaqachon mavjud");

            students.AddRange(list);
        }

        public void Update(Student updated)
        {
            Validate(updated);

            var student = GetById(updated.Id);
            student.Name = updated.Name;
            student.Age = updated.Age;
        }

        public void Remove(int id)
        {
            var student = GetById(id);
            students.Remove(student);
        }
    }
}