using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bank
{
    internal class Bank
    {

        // Private object
        public float Balance { get; set; }

        // Empty construct
        public Bank() { Balance = 0; }
        // Construct
        public Bank(float balance) { Balance = balance; }

        // Get money
        public virtual void GetMoney(int money) { Balance -= money; }

        // Put money
        public virtual void PutMoney(int money) { Balance += money; }

        // Print money
        public virtual void PrintMoney() { Console.WriteLine(Balance); }

    }

}
