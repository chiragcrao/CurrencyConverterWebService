using CurrencyConverterBusinessLogic.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterBusinessLogic.Interfaces
{
    public interface ICurrencyConverterService
    {
        ConvertResponse Convert(
            string sourceCurrency,
            string targetCurrency,
            decimal amount);
    }
}
