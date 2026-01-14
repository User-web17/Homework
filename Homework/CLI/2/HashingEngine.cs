using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Homework.CLI._2
{
    public class HashingEngine
    {
        public string str { get; set; }
        public int value { get; set; }

        public HashingEngine()
        {
            str = Console.ReadLine()!;
            value = Int32.Parse(Console.ReadLine()!);
        }
        public string Hash()
        {
            const string alphabet = "abcdefghijklmnopqrstuvwxyz";
            int shift = value % alphabet.Length;

            var result = new StringBuilder();

            foreach (char c in str.ToLower())
            {
                int index = alphabet.IndexOf(c);

                if (index == -1)
                {
                    result.Append(c);
                    continue;
                }

                int newIndex = (index + shift) % alphabet.Length;
                result.Append(alphabet[newIndex]);
            }

            return result.ToString();
        }
    }
}
