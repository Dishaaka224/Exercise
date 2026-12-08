using System;

namespace Exercise
{
    class Program
    {
        static void Main(string[] args)
        {
            var studentService = new StudentService();
            var student = new Student { Id = 1, Name = "Dilshod", Age = 20 };
            studentService.AddStudent(student);
        }
    }
}