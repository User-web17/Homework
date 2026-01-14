using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Opperators._1
{
    public class Book
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Author { get; set; }
        public DateTime Date { get; set; }
        public Book()
        {
            Console.Write("Title: ");
            Title = Console.ReadLine()!;
            Console.Write("Description: ");
            Description = Console.ReadLine()!;
            Console.Write("Author: ");
            Author = Console.ReadLine()!;
            Console.Write("Date: ");
            Date = DateTime.Parse(Console.ReadLine()!);
        }

        private Book(string title, string desc, string author, DateTime date)
        {
            Title = title;
            Description = desc;
            Author = author;
            Date = date;
        }

        public static Book operator +(Book first, Book second)
        {
            return new Book(
                title: first.Title + " & " + second.Title,
                desc: first.Description + " | " + second.Description,
                author: first.Author + " & " + second.Author,
                date: first.Date > second.Date ? first.Date : second.Date
            );
        }

        public override string ToString()
        {
            return $"-- Book --\nTitle: {Title}\nDescription: {Description}\nAuthor: {Author}\nDate: {Date.ToString()}";
        }
    }
}
