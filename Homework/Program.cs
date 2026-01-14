using Homework.Classes._1;
using Homework.CLI._1;
using Homework.CLI._2;
using Homework.CLI._3;
using Homework.Interfaces._1;
using Homework.Interfaces._2;
using Homework.Operators._2;
using Homework.Opperators._1;
using System.Linq.Expressions;
using Homework.GC._1;
using Homework.GC._2;

namespace Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // CLI
            // 1
            //StringWrapper sw = new StringWrapper();
            //Console.WriteLine($"The sum is: {sw.CalculateSum()}");
            //Console.WriteLine(sw.CalculateSub());

            // 2
            //HashingEngine he = new HashingEngine();
            //Console.WriteLine(he.Hash());

            // 3
            //StringChecker sc = new StringChecker();
            //Console.WriteLine(sc.CheckStr());
            //Console.WriteLine($"Actions: {sc.CountWord()}");


            // Classes
            // 1
            //Website wb = new Website();
            //Console.WriteLine(wb.ToString());
            // 2
            //Magazine mg = new Magazine();
            //Console.WriteLine(mg.ToString());
            // 3
            //Shop sh = new Shop();
            //Console.WriteLine(sh.ToString());

            // Operators
            // 1
            //BookList bl = new BookList();
            //bl.Menu();

            // 2
            //Fraction fract = new Fraction(1, 2);
            //Fraction fract1 = new Fraction(3, 5);
            //Fraction fract2 = new Fraction(7, 4);

            //Console.WriteLine("Fractions:");
            //Console.WriteLine($"fract  = {fract}");
            //Console.WriteLine($"fract1 = {fract1}");
            //Console.WriteLine($"fract2 = {fract2}");
            //Console.WriteLine();

            //Console.WriteLine("Addition:");
            //Console.WriteLine($"fract + fract1 = {fract + fract1}");
            //Console.WriteLine($"fract1 + fract2 = {fract1 + fract2}");
            //Console.WriteLine();

            //Console.WriteLine("Subtraction:");
            //Console.WriteLine($"fract - fract1 = {fract - fract1}");
            //Console.WriteLine($"fract2 - fract = {fract2 - fract}");
            //Console.WriteLine();

            //Console.WriteLine("Multiplication:");
            //Console.WriteLine($"fract * fract1 = {fract * fract1}");
            //Console.WriteLine($"fract1 * fract2 = {fract1 * fract2}");
            //Console.WriteLine();

            //Console.WriteLine("Division:");
            //Console.WriteLine($"fract / fract1 = {fract / fract1}");
            //Console.WriteLine($"fract2 / fract = {fract2 / fract}");
            //Console.WriteLine();

            //Console.WriteLine("Equality:");
            //Console.WriteLine($"fract == fract1 : {fract == fract1}");
            //Console.WriteLine($"fract != fract1 : {fract != fract1}");
            //Console.WriteLine($"fract == new Fraction(2, 4) : {fract == new Fraction(2, 4)}");
            //Console.WriteLine();

            //Console.WriteLine("Decimals:");
            //Console.WriteLine($"fract  = {fract.ToDouble()}");
            //Console.WriteLine($"fract1 = {fract1.ToDouble()}");
            //Console.WriteLine($"fract2 = {fract2.ToDouble()}");
            //Console.WriteLine();

            // Interfaces
            // 1
            //TvRemoteControl trc = new TvRemoteControl("TV", true, 1);
            //Console.WriteLine(trc.ToString());
            //trc.TurnOn();
            //trc.SetChannel(91);
            //trc.TurnOff();
            //Console.WriteLine(trc.ToString());

            //RadioRemoteControl rrc = new RadioRemoteControl("Radio", false, 2);
            //Console.WriteLine(rrc.ToString());
            //rrc.ToString();
            //rrc.TurnOn();
            //rrc.SetChannel(50);
            //rrc.TurnOff();
            //Console.WriteLine(rrc.ToString());

            // 2
            //EmailValidator ev = new EmailValidator("smth@gmail.com");
            //ev.Validate();

            //PasswordValidator pv = new PasswordValidator("1234567890");
            //pv.Validate();

            // GC
            // 1
            //DateTime dt = new DateTime(1900, 11, 10);
            //Book1 book = new Book1("Title", "Author", dt, 154);

            //book.Dispose();

            // 2
            //using (Library library = new Library())
            //{
            //    library.PrintInfo();
            //}

            // 
        }
    }
}
