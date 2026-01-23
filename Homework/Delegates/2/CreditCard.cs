using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace Homework.Delegates._2
{
    public class Creditcard
    {
        public string _number { get; set; }
        public string _user { get; set; }
        public DateTime _expirydate { get; set; }
        public int _pin { get; set; }
        public double _creditlimit { get; set; }
        public double _balance  { get; set; }

        private bool _creditinuse = false;
        public Creditcard(string number, 
            string user, 
            DateTime expirydate,
            int pin,
            double creditlimit,
            double balance)
        {
            _number = number;
            _user = user;
            _expirydate = expirydate;
            _pin = pin;
            _creditlimit = creditlimit;
            _balance = balance;

        }

        public event Action<double> AccountReplenished;
        public event Action<double> MoneySpent;
        public event Action CreditStarted;
        public event Action<double> TargetAmountReached;
        public event Action PinChanged;

        public void Replenish(double amount)
        {
            _balance += amount;
            AccountReplenished?.Invoke(amount);
        }

        public void Spend(double amount)
        {
            if (_balance - amount < -_creditlimit)
                throw new InvalidOperationException("Credit limit exceeded");

            _balance -= amount;
            MoneySpent?.Invoke(amount);

            if (_balance < 0 && !_creditinuse)
            {
                _creditinuse = true;
                CreditStarted?.Invoke();
            }
        }

        public void CheckTargetAmount(double target)
        {
            if (_balance >= target)
                TargetAmountReached?.Invoke(_balance);
        }

        public void ChangePin(int newPin)
        {
            _pin = newPin;
            PinChanged?.Invoke();
        }

        public override string ToString()
        {
            return $"--- Credit Card ---\nNumber: {_number}\n" +
                $"User: {_user}\n" +
                $"Expires: {_expirydate.Month}/{_expirydate.Year}\n" +
                $"PIN: {_pin}\n" +
                $"Credit Limit: {_creditlimit}$\n" +
                $"Balance: {_balance}$\n" +
                $"Credit in use: {_creditinuse}";
        }
    }
}
