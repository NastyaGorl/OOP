using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation_27._03._2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student1 = new Student();
            Student student2 = new Student("Anna");
            Student student3 = new Student("Ivan", 22, "223");

            student1.PrintInt();
            student2.PrintInt();
            student3.PrintInt();
        }
    }
    class Student 
    {
        public string Name;
        public int Age;
        public string Group;
        public Student() 
        {
            Name = "Без название";
            Age = 0;
            Group = "Без группы";
            Console.WriteLine("Создан студент по умолчанию");
        }
        public Student(string name) : this() 
        { 
            Name = name;
            Console.WriteLine("Студенту было присвоено имя!");
        }
        public Student(string name, int age, string group) 
        {
            Name = name;
            Age = age;
            Group = group;
            Console.WriteLine("Сработал конструктор со всеми парметрами");
        }
        public void PrintInt() 
        {
            Console.WriteLine($"Имя студента: {Name}." + $"Возраст студента: {Age}. Группа студента: {Group}");
        }
    }
}
