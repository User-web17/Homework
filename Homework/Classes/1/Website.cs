using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Classes._1
{
    public class Website
    {
        public string Name { get; set; } = null!;
        public string Url { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Ip { get; set; } = null!;

        public Website()
        {
            Console.Write("Website Name: ");
            Name = Console.ReadLine()!;
            Console.Write("Website Url: ");
            Url = Console.ReadLine()!;
            Console.Write("Website Description: ");
            Description = Console.ReadLine()!;
            Console.Write("Website Ip: ");
            Ip = Console.ReadLine()!;
        }
        public override string ToString()
        {
            return $"-- Website --\nName: {Name}\nUrl: {Url}\nDescription: {Description}\nIP: {Ip}";
        }
    }
}
