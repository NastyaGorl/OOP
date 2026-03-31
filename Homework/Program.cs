using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car1 = new Car();
            Car car2 = new Car("Toyota", "Camry");
            Car car3 = new Car("Hyundai", "Solaris", 2010, "2245000 ruble");

            car1.Display();
            car2.Display();
            car3.Display();
        }
    }
    class Car 
    {
        public string Brand;
        public string Model;
        public int Year;
        public string Price;
        public Car() 
        {
            Brand = "Без бренда";
            Model = "Без модели";
            Year = 0;
            Price = "Без цены";
            Console.WriteLine("Создан автомобиль по умолчанию");
        }
        public Car(string brand, string model) : this() 
        { 
            Brand = brand;
            Model = model;
            Console.WriteLine("Бренду и модели были присвоены значения");
        }
        public Car(string brand, string model, int year, string price) 
        {
            Brand = brand;
            Model = model;
            Year = year;
            Price = price;
            Console.WriteLine("Сработал конструктор со всеми параметрами");
        }
        public void Display()
        {
            Console.WriteLine($"Автомобиль: {Brand}, {Model} + год: {Year}. Цена автомобиля: {Price}");
        }
    }
}
