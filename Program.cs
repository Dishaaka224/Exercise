using System;
using System.Linq;

namespace Exercise
{
    class Program
    {
        static void Main(string[] args)
        {
            var service = new StudentService();

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("++++++=== Student menyusi ===++++++");
                Console.WriteLine("1 - Studentlarni ko'rsatish");
                Console.WriteLine("2 - Student qo'shish");
                Console.WriteLine("3 - Studentni yangilash (Update)");
                Console.WriteLine("4 - Studentni o'chirish (Delete)");
                Console.WriteLine("0 - Chiqish");
                Console.Write("Tanlang: ");

                string? choice = Console.ReadLine();

                if (choice == "0")
                    break;

                try
                {
                    switch (choice)
                    {
                        case "1":
                            ShowAll(service);
                            break;
                        case "2":
                            AddStudent(service);
                            break;
                        case "3":
                            UpdateStudent(service);
                            break;
                        case "4":
                            DeleteStudent(service);
                            break;
                        default:
                            Console.WriteLine("Noto'g'ri tanlov, qayta urinib ko'ring.");
                            break;
                    }
                }
                catch (StudentNotFoundException ex)
                {
                    Console.WriteLine($"Xato: {ex.Message}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Validatsiya xatosi: {ex.Message}");
                }
            }
        }

        static void ShowAll(StudentService service)
        {
            var students = service.GetAll();

            if (!students.Any())
            {
                Console.WriteLine("Studentlar yo'q.");
                return;
            }

            Console.WriteLine("\nId | Ism | Yosh");
            foreach (var s in students)
                Console.WriteLine($"{s.Id} | {s.Name} | {s.Age}");
        }

        static void AddStudent(StudentService service)
        {
            var student = new Student
            {
                Id = ReadInt("Id: "),
                Name = ReadString("Ism: "),
                Age = ReadInt("Yosh: ")
            };

            service.Add(student);
            Console.WriteLine("Student qo'shildi.");
        }

        static void UpdateStudent(StudentService service)
        {
            int id = ReadInt("Yangilanadigan student Id si: ");

            var current = service.GetById(id); // topilmasa xato tashlaydi
            Console.WriteLine($"Hozirgi ma'lumot: {current.Name}, {current.Age} yosh");

            var updated = new Student
            {
                Id = id,
                Name = ReadString("Yangi ism: "),
                Age = ReadInt("Yangi yosh: ")
            };

            service.Update(updated);
            Console.WriteLine("Student yangilandi.");
        }

        static void DeleteStudent(StudentService service)
        {
            int id = ReadInt("O'chiriladigan student Id si: ");

            service.Remove(id);
            Console.WriteLine("Student o'chirildi.");
        }

        // Harf kiritilsa dastur yiqilmasligi uchun
        static int ReadInt(string message)
        {
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;

                Console.WriteLine("Iltimos, son kiriting.");
            }
        }

        static string ReadString(string message)
        {
            Console.Write(message);
            return Console.ReadLine() ?? string.Empty;
        }
    }
}
    