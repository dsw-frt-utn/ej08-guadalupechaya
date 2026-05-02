using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    public class Sale
    {
        public decimal amount;

        public virtual decimal CalculateTotal()
        {
            return amount;
        }
    }
}
