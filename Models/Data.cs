using System;
using System.Collections.Generic;
namespace Models
{
    public class Data
    {
        public static List<Student> Students { get; set; }  


        static Data()
        {
            Students = new List<Student>
            {
                new Student { Id = 1, Name = "Dilshod", Age = 18 },
                new Student { Id = 2, Name = "Sardor", Age = 19 },
                new Student { Id = 3, Name = "Abror", Age = 20 }
            };
        }
    }
}