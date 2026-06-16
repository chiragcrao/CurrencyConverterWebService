using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterBusinessLogic.Models
{
    public class ExchangeRateOptions
    {
        public Dictionary<string, decimal> Rates { get; set; } = new();
    }
}
