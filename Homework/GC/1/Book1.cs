using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.GC._1
{
    public class Book1 : IDisposable
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public DateTime Year { get; set; }
        public int Pages { get; set; }
        public Book1(string title, string author, DateTime year, int pages)
        {
            Title = title;
            Author = author;
            Year = year;
            Pages = pages;
        }

        public Book1()
        {
            Console.Write("Enter title: ");
            Title = Console.ReadLine()!;
            Console.Write("Enter author: ");
            Author = Console.ReadLine()!;
            Console.Write("Enter year(yy/mm/dd): ");
            Year = DateTime.Parse(Console.ReadLine()!);
            Console.Write("Enter amount of pages: ");
            Pages = Int32.Parse(Console.ReadLine()!);
        }

        ~Book1()
        {
            Console.WriteLine("Finalized successfully");
        }

        public void Dispose()
        {
            Console.WriteLine("Disposed successfully");
        }
        public override string ToString()
        {
            return $"--- Book ---\nTitle: {Title}\nAuthor: {Author}\nYear: {Year.Year}\nPages: {Pages} \n";
        }
    }
}
