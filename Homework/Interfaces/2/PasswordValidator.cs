using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Interfaces._2
{
    public class PasswordValidator : IValidator
    {
        public string Password { get; set; }
        public PasswordValidator(string password)
        {
            Password = password;
        }

        public void Validate()
        {
            string[] samples = { "1234567890", "12341234", "14886742" };
            bool isValid = !samples.Any(n =>
            Password.Contains(n, StringComparison.OrdinalIgnoreCase));
            Console.WriteLine(isValid ? "Original password" : "This is a sample");
        }
    }
}
