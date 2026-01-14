using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Homework.CLI._1
{
    public class StringWrapper
    {
        public string str { get; set; }
        public StringWrapper()
        {
            Console.Write("Enter an expression: ");
            str = Console.ReadLine()!;
        }

        public int CalculateSum()
        {
            string[] numbersArray = str.Split('+');
            int sum = numbersArray.Sum(n => Int32.Parse(n));
            return sum;
        }
        public int CalculateSub()
        {
            string input = str.Replace(" ", "");
            string[] numbersArray = input.Split('-');

            int result = Int32.Parse(numbersArray[0]) - numbersArray.Skip(1).Sum(n => Int32.Parse(n));
            return result;
        }

    }
}
