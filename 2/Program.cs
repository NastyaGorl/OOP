using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book[] books = new Book[3];
            books[0] = new Book();
            books[1] = new Book("Анна Снегина", "Сергей Есенин");
            books[2] = new Book("Мастер и Маргарита", "Михаил Афанасьевич Булгаков", 1928, 10000);

            double precent = 0;
            books[1].ApplyDiscount(precent);
            books[2].ApplyDiscount(precent);

            books[0].Printlnfo();
            books[1].Printlnfo();
            books[2].Printlnfo();

            books[1].GetTotalBooks();
        }
    }
    interface IDiscountable
    {
        void AplyDiscountable(double percent);
        double GetDiscountedPrice();
    }
    class Book 
    {
        public string Title;
        public string Author;
        public int Year;
        public double Price;
        private double discountPercent = 0;
        public int totalBooksCreated = 0;
        public Book() 
        {
            Title = "Неизвестно";
            Author = "Неизвестно";
            Year = 2000;
            Price = 0.0;
        }
        
        public Book (string title, string author) : this()
        {
            Title = title;
            Author = author;
        }
        public Book (string title, string author, int year, double price) 
        { 
            Title = title;
            Author = author;
            Year = year;
            Price = price;
        }
        public void ApplyDiscount(double percent) 
        {
            if (percent >= 0 && percent <= 50)
            {
                discountPercent = percent;
                Console.WriteLine($"Применена скидка {percent}% к книге {Title}");
            }
            else 
            {
                Console.WriteLine("Неверный ввод (должно быть от 0 до 50)");
                discountPercent = 0;
            }
        }
        public double GetDiscountedPrice() 
        {
            Price = Price * (1 - discountPercent / 100);
            return Price;
        }
        public void Printlnfo() 
        {
            Console.WriteLine($"название: {Title}, Автор: {Author}, Год издания: {Year}, Цена: {Price}, Цена со скидкой: {GetDiscountedPrice()}");
        }
        public int GetTotalBooks() 
        {
            return totalBooksCreated;
        }

    }
}
