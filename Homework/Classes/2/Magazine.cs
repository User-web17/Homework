using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;

namespace Homework.Classes._1
{
    public class Magazine
    {
        public string Name { get; set; } = null!;
        public DateTime Date { get; set; }
        public string Description { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public MailAddress Email { get; set; }

        public Magazine()
        {
            Console.Write("Magazine Name: ");
            Name = Console.ReadLine()!;
            Console.Write("Magazine Creation Date (yyyy-mm-dd): ");
            DateTime date = DateTime.Parse(Console.ReadLine()!);
            Date = date;
            Console.Write("Magazine Description: ");
            Description = Console.ReadLine()!;
            Console.Write("Magazine Phone: ");
            Phone = Console.ReadLine()!;
            while (true)
            {
                Console.Write("Magazine Email: ");
                string input = Console.ReadLine()!;
                try
                {
                    Email = new MailAddress(input);
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid email format. Please try again.");
                }
            }
        }
        public override string ToString()
        {
            return $"-- Magazine --\nName: {Name}\nDate: {Date.ToString()}\nDescription: {Description}\nContact Phone: {Phone}\nContact Email: {Email.Address}";
        }
    }
}
