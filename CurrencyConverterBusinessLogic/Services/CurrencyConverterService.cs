using CurrencyConverterBusinessLogic.Interfaces;
using CurrencyConverterBusinessLogic.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterBusinessLogic.Services
{
    public class CurrencyConverterService : ICurrencyConverterService
    {
        private readonly IConfiguration _configuration;

        public CurrencyConverterService(
            IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public ConvertResponse Convert(
            string sourceCurrency,
            string targetCurrency,
            decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException(
                    "Amount must be greater than zero.");

            sourceCurrency = sourceCurrency.ToUpper();
            targetCurrency = targetCurrency.ToUpper();

            if (sourceCurrency == targetCurrency)
            {
                return new ConvertResponse
                {
                    ExchangeRate = 1,
                    ConvertedAmount = amount
                };
            }

            var rate = GetExchangeRate(
                sourceCurrency,
                targetCurrency);

            return new ConvertResponse
            {
                ExchangeRate = rate,
                ConvertedAmount = amount * rate
            };
        }

        private decimal GetExchangeRate(
            string sourceCurrency,
            string targetCurrency)
        {
            var pair =
                $"{sourceCurrency}_TO_{targetCurrency}";

            var envValue =
                Environment.GetEnvironmentVariable(pair);

            if (!string.IsNullOrWhiteSpace(envValue))
            {
                return decimal.Parse(envValue);
            }

            var configValue =
                _configuration[$"ExchangeRates:{pair}"];

            if (string.IsNullOrWhiteSpace(configValue))
            {
                throw new ArgumentException(
                    $"Currency pair {pair} not supported.");
            }

            return decimal.Parse(configValue);
        }
    }
}
