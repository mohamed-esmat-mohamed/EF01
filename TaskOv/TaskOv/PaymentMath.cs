using System;
using System.Collections.Generic;
using System.Text;

namespace TaskOv
{
    internal class PaymentMath
    {
        public decimal Balance { get; set; }
        public PaymentMath(decimal balance)
        {
            Balance = balance;
        }
        public virtual bool Charge(int amount)
        {
            if (amount > Balance)
            {
                return false;
            }
            Balance = Balance - amount;
            return true;
        }

    }
}

































//namespace PaymentSystem
//{
//    class CreditCard : PaymentMethod
//    {
//        public int CreditLimit { get; }

//        public CreditCard(int balance, int creditLimit)
//            : base(balance)
//        {
//            CreditLimit = creditLimit;
//        }

//        public override bool Charge(int amount)
//        {
//            if (Balance - amount < -CreditLimit)
//            {
//                return false;
//            }

//            Balance -= amount;
//            return true;
//        }
//    }
//}