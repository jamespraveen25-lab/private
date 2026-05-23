using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace @private
{
    public class bank
    {
        private double balance;

        public void deposit(double amount)
        {
            balance += amount;
        }
        public void showbalance()
        {
            Console.WriteLine("balance is " + balance);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            bank bank = new bank();
            bank.deposit(60000);
            bank.showbalance();
        }
    }
}
