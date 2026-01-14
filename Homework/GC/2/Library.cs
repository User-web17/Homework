using Homework.Opperators._1;
using System;
using System.Collections.Generic;
using System.Text;
using Homework.GC._1;

namespace Homework.GC._2
{
    public class Library : IDisposable
    {
        public string Name { get; set; }
        public List<Book1> Book1s { get; set; }
        public Library(List<Book1> book1s, string name)
        {
            Book1s = book1s;
            Name = name;
        }
        public Library()
        {
            Book1s = new List<Book1>();
            Console.Write("Library's name: ");
            Name = Console.ReadLine()!;
            Console.Write("How many books to add: ");
            int userinput = Int32.Parse(Console.ReadLine()!);
            for (int i = 0; i < userinput; i++)
            {
                Book1 book = new Book1();
                Book1s.Add(book);
            }
        }

        public void PrintInfo()
        {
            foreach (Book1 book in Book1s)
            {
                Console.WriteLine(book.ToString());
            }
        }
        public void Dispose()
        {
            Book1s.Clear();
            Console.WriteLine("List of books was successfully disposed!");
        }
    }
}
