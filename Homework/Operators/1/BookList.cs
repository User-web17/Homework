using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;

namespace Homework.Opperators._1
{
    public class BookList
    {
        public string Name { get; set; } = null!;
        public Book[] books { get; set; } = null!;

        public BookList()
        {
            Console.WriteLine();
            Name = Console.ReadLine()!;
            books = new Book[0];
        }

        public void AddBook(Book book)
        {
            books.Append(book).ToArray();
        }
        public void RemoveBook(Book book)
        {
            books = books.Where(n => n != book).ToArray();
        }
        public Book? FindBookByIndex(int index)
        {
            if (index >= 0 && index < books.Length)
                return books[index];
            return null;
        }
        public int FindIndexByBook(Book[] bookss, Book book1)
        {
            for (int i = 0; i < bookss.Length; i++)
            {
                if (bookss[i] == book1)
                {
                    return i;
                }
            }
            return -1;
        }

        public void Menu()
        {
            while (true)
            {
                Console.WriteLine("\n--- Book List Menu ---");
                Console.WriteLine("1. Add a book");
                Console.WriteLine("2. Remove a book");
                Console.WriteLine("3. Show all books");
                Console.WriteLine("4. Find book by index");
                Console.WriteLine("5. Exit");
                Console.Write("Choose an option: ");

                string? input = Console.ReadLine();
                int user_input;

                if (!int.TryParse(input, out user_input))
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    continue;
                }

                switch (user_input)
                {
                    case 1:
                        Book newBook = new Book();
                        AddBook(newBook);
                        Console.WriteLine("Book added!");
                        break;

                    case 2:
                        Console.Write("Enter index of book to remove: ");
                        int removeIndex;
                        if (int.TryParse(Console.ReadLine(), out removeIndex))
                        {
                            Book? bookToRemove = FindBookByIndex(removeIndex);
                            if (bookToRemove != null)
                            {
                                RemoveBook(bookToRemove);
                                Console.WriteLine("Book removed!");
                            }
                            else
                                Console.WriteLine("Invalid index.");
                        }
                        else
                            Console.WriteLine("Invalid input.");
                        break;

                    case 3:
                        if (books.Length == 0)
                            Console.WriteLine("No books in the list.");
                        else
                            for (int i = 0; i < books.Length; i++)
                                Console.WriteLine($"{i}. {books[i].Title} by {books[i].Author}");
                        break;

                    case 4:
                        Console.Write("Enter index of book to view: ");
                        int findIndex;
                        if (int.TryParse(Console.ReadLine(), out findIndex))
                        {
                            Book? found = FindBookByIndex(findIndex);
                            if (found != null)
                                Console.WriteLine(found);
                            else
                                Console.WriteLine("No book at that index.");
                        }
                        else
                            Console.WriteLine("Invalid input.");
                        break;

                    case 5:
                        Console.WriteLine("Exiting menu...");
                        return;

                    default:
                        Console.WriteLine("Invalid option. Try again.");
                        break;
                }
            }
        }

    }
}
