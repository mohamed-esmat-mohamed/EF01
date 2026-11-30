using System;
using System.Collections.Generic;
using System.Text;

namespace TaskOv
{
    internal class CreditCard:PaymentMath
    {
        public int CreditLimit { get; }

        public CreditCard(int balance, int creditLimit)
            : base(balance)
        {
            CreditLimit = creditLimit;
        }

        public override bool Charge(int amount)
        {
            if (amount > Balance + CreditLimit)
            {
                return false;
            }
            Balance = Balance - amount;
            return true;
            
            
        }
    }
}



