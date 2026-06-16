using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterBusinessLogic.Models
{
    public class ConvertResponse
    {
        public decimal ExchangeRate { get; set; }

        public decimal ConvertedAmount { get; set; }
    }
}
