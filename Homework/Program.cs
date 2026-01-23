using Homework.Classes._1;
using Homework.CLI._1;
using Homework.CLI._2;
using Homework.CLI._3;
using Homework.Collections._1;
using Homework.Delegates._2;
using Homework.GC._1;
using Homework.GC._2;
using Homework.Interfaces._1;
using Homework.Interfaces._2;
using Homework.Operators._2;
using Homework.Opperators._1;
using System.Linq.Expressions;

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

            // Collections
            // 1
            //FindMedian<int> fm = new FindMedian<int>();
            //List<int> ints = new List<int>() { 1, 2, 3, 5, 6 };
            //List<int> ints1 = new List<int>() { 1, 2, 3, 4, 5, 6 };
            //List<int> ints2 = null;

            //fm.GetIntMedian(ints);
            //fm.GetIntMedian(ints1);
            //try
            //{
            //    fm.GetStringMedian(ints2);
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine(ex.Message);
            //}

            // 2
            //FindMedian<string> fms = new FindMedian<string>();
            //var strings = new List<string> {
            //    "banana", "cherry", "apple", "pineapple", "pear"
            //};
            //var strings1 = new List<string> {
            //    "banana", "cherry", "apple", "pineapple", "pear", "strawberry"
            //};

            //List<string> strings2 = null;
            //fms.GetStringMedian(strings);
            //fms.GetStringMedian(strings1);
            //try
            //{
            //    fms.GetStringMedian(strings2);
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine(ex.Message);
            //}

            // Delegates
            // 1
            //DateTime dt = DateTime.Now;
            //Action<DateTime> ShowTime = s => Console.WriteLine($"{s.Hour}:{s.Minute}:{s.Second}");
            //ShowTime(dt);

            //Action<DateTime> ShowDate = s => Console.WriteLine($"{s.Month}/{s.Day}/{s.Year}");
            //ShowDate(dt);

            //Action<DateTime> ShowDay = s => Console.WriteLine(s.DayOfWeek);
            //ShowDay(dt);

            //Func<int, int, int> CalculateTriangleArea = (a, h) => (a * h) / 2;
            //Console.WriteLine(CalculateTriangleArea(10, 25));

            //Func<int, int, int> CalculateRectangleArea = (a, b) => (a + b) * 2;
            //Console.WriteLine(CalculateRectangleArea(10, 25));

            // Predicate = only bool

            // 2
            //Creditcard card = new Creditcard(
            //    "6767 1452 8842 2169",
            //    "Petro Poroshenko",
            //    DateTime.Now.AddYears(7),
            //    1234,
            //    2000.0,
            //    1000.0);

            //card.AccountReplenished += sum =>
            //    Console.WriteLine($"Account replenished: +{sum}");

            //card.MoneySpent += sum =>
            //    Console.WriteLine($"Money spent: -{sum}");

            //card.CreditStarted += () =>
            //    Console.WriteLine("Credit money started");

            //card.TargetAmountReached += balance =>
            //    Console.WriteLine($"Target reached! Balance: {balance}");

            //card.PinChanged += () =>
            //    Console.WriteLine("PIN changed");

            //Console.WriteLine(card.ToString());
            //card.Spend(1500.0);
            //card.Replenish(3000.0);
            //card.ChangePin(4321);
            //Console.WriteLine(card.ToString());


        }
    }
}
