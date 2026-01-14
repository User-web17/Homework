using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Interfaces._2
{
    public class EmailValidator : IValidator
    {
        public string Email { get; set; }
        public EmailValidator(string email)
        {
            Email = email;
        }

        public void Validate()
        {
            string[] samples = { "@gmail.com", "@ukr.net", "@ukr.education"};
            bool isValid = samples.Any(x =>
                Email.Contains(x, StringComparison.OrdinalIgnoreCase));
            Console.WriteLine(isValid ? "Your email was verified" : "Your email is invalid");
        }
    }
}
