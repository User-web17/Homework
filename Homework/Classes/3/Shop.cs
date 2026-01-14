using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;

namespace Homework.Classes._1
{
    public class Shop
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public MailAddress Email { get; set; }

        public Shop()
        {
            Console.Write("Shop Name: ");
            Name = Console.ReadLine()!;
            Console.Write("Shop Address: ");
            Address = Console.ReadLine()!;
            Console.Write("Shop Description: ");
            Description = Console.ReadLine()!;
            Console.Write("Shop Phone: ");
            Phone = Console.ReadLine()!;

            while (true)
            {
                Console.Write("Shop Email: ");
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
            return $"-- Shop --\nName: {Name}\nAddress: {Address}\nDescription: {Description}\nContact Phone: {Phone}\nContact Email: {Email.Address}";
        }
    }
}
