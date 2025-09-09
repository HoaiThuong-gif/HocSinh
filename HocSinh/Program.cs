using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Cache;
using System.Text;
using System.Threading.Tasks;

namespace HocSinh
{
    class Student
    {
        public int Id;
        public string Name;
        public int Age;
        public Student(int id, string name, int age)
        {
            Id = id;
            Name = name;
            Age = age;
        }
        public void ShowInfo()
        {
            Console.WriteLine($"Id: {Id}, Name: {Name}, Age: {Age}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>();
            students.Add(new Student(1, "Anh", 14));
            students.Add(new Student(2, "Huy", 21));
            students.Add(new Student(3, "Khang", 10));
            students.Add(new Student(4, "Thuong", 20));
            students.Add(new Student(5, "Truong", 15));

            //in danh sach toan bo danh sach hoc sinh
            Console.WriteLine("Danh sach hoc sinh:");
            foreach (Student s in students)
            {
                s.ShowInfo();
            }

            //in danh sach hoc sinh co tuoi tu 15 den 18
            Console.WriteLine("\nDanh sach hoc sinh co tuoi tu 15 den 18:");
            foreach (Student s in students.Where(i => i.Age >= 15 && i.Age <= 18))
            {
                s.ShowInfo();
            }

            //in danh sach hoc sinh ten bat dau bang chu A
            Console.WriteLine("\nDanh sach hoc sinh ten bat dau bang chu A:");
            foreach (Student s in students.Where(i => i.Name.StartsWith("A")))
            {
                s.ShowInfo();
            }

            //tong tuoi cua tat ca hoc sinh trong danh sach
            Console.WriteLine($"\nTong tuoi cua tat ca hoc sinh trong danh sach: {students.Sum(i => i.Age)}");

            //in ra hoc sinh co tuoi lon nhat
            Console.WriteLine("\nHoc sinh co tuoi lon nhat:");
            foreach (Student s in students.Where(i => i.Age == students.Max(j => j.Age)))
            {
                s.ShowInfo();

            }

            //sap xep danh sach theo tuoi tang dan
            Console.WriteLine("\nDanh sach hoc sinh sap xep theo tuoi tang dan:");
            foreach (Student s in students.OrderBy(i => i.Age))
            {
                s.ShowInfo();
            }
        }
    }
}
