using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Schema;
using static System.Net.Mime.MediaTypeNames;

namespace Homework.CLI._3
{
    public class StringChecker
    {
        public string str = """
To be, or not to be, that is the question,
Whether 'tis nobler in the mind to suffer
The slings and arrows of outrageous fortune,
Or to take arms against a sea of troubles,
by opposing end them? To die: to sleep;
No more; and by a sleep to say we end
The heart-ache and the thousand natural shocks
That flesh is heir to, 'tis a consummation
Devoutly to be wish'd. To die, to sleep
""";
        public string badword { get; set; } = null!;

        public StringChecker()
        {
            badword = Console.ReadLine()!;
        }

        public string CheckStr()
        {
            if (str.Contains(badword))
            {
                string result = new string('*', badword.Length);
                str = str.Replace(badword, result);
            }

            return str;
        }

        public int CountWord()
        {
            string newstr = CheckStr();
            string result = new string('*', badword.Length);

            if (string.IsNullOrEmpty(newstr) || string.IsNullOrEmpty(badword))
                return 0;

            int count = 0;
            int index = 0;

            while ((index = newstr.IndexOf(result, index, StringComparison.Ordinal)) != -1)
            {
                count++;
                index += 3;
            }

            return count;
        }
    }
}
