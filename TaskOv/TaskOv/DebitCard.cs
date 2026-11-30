using System;
using System.Collections.Generic;
using System.Text;

namespace TaskOv
{
    internal class DebitCard : PaymentMath
    {
        public DebitCard(decimal balance) : base(balance)
        {
        }
    }
}
