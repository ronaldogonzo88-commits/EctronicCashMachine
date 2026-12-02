using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EctronicCashMachine
{
    class Account
    {
        private string accountHolder;
        private string pin;
        private decimal balance;
        private string lastTransaction;

        public Account(string aH, string p, decimal b, string lT)
        {
            accountHolder = aH;
            pin = p;
            balance = b;
            lastTransaction = lT;
        }

        public string AccountHolder
        { get
            { return accountHolder; }
            set { accountHolder = value; }
        }

        public string Pin
        { get
            { return pin; }
            set {  pin = value; }
        }

        public decimal Balance
        { get 
            { return balance; } 
            set {  balance = value; }
        }

        public string LastTransaction
        { get
            { return lastTransaction; }
            set {  lastTransaction = value; }
        }
    }
}
