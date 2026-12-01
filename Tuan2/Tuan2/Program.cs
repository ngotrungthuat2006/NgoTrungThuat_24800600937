using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Tuan2
{
    class Program
    {
        static void Main(string[] args)
        {
         
            List<Student> students = new List<Student>()
            {
                new Student(1, "Hachimi", 16),
                new Student(2, "Alex", 14),
                new Student(3, "Gugugaga", 18),
                new Student(4, "Sam", 20),
                new Student(5, "Mambo", 15)
            };

            // a
            Console.WriteLine("a.Danh sach toan bo hoc sinh");
            foreach (Student s in students)
            {
                s.Xuat();
            }

            // b
            Console.WriteLine("\n b.Hoc sinh co tuoi tu 15 đen 18");
            var dsTuoi15Den18 = students.Where(s => s.Age >= 15 && s.Age <= 18);
            foreach (Student s in dsTuoi15Den18)
            {
                s.Xuat();
            }

            // c
            Console.WriteLine("\n c.Hoc sinh co ten bat đau bang chu 'a' ");
            var dsTenChuA = students.Where(s => s.Name.StartsWith("A"));
            foreach (Student s in dsTenChuA)
            {
                s.Xuat();
            }

            // d
            Console.WriteLine("\n d.Tong tuoi cua tat ca hoc sinh");
            int tongTuoi = students.Sum(s => s.Age);
            Console.WriteLine("Tong tuoi: " + tongTuoi);

            // e
            Console.WriteLine("\n e.Hoc sinh co tuoi lon nhat");
            int maxAge = students.Max(s => s.Age);
            var dsTuoiLonNhat = students.Where(s => s.Age == maxAge);
            foreach (Student s in dsTuoiLonNhat)
            {
                s.Xuat();
            }

            // f
            Console.WriteLine("\n f.Danh sach sap xep theo tuoi tang dan");
            var dsSapXep = students.OrderBy(s => s.Age);
            foreach (Student s in dsSapXep)
            {
                s.Xuat();
            }
        }
    }
}
