using CurrencyConverterBusinessLogic.Models;
using CurrencyConverterBusinessLogic.Services;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterTest
{
    public class CurrencyConverterServiceTests
    {
        private static CurrencyConverterService CreateService(
            Dictionary<string, string?>? exchangeRates = null)
        {
            exchangeRates ??= new Dictionary<string, string?>
            {
                ["ExchangeRates:USD_TO_INR"] = "74",
                ["ExchangeRates:INR_TO_USD"] = "0.013",
                ["ExchangeRates:USD_TO_EUR"] = "0.85",
                ["ExchangeRates:EUR_TO_USD"] = "1.18",
                ["ExchangeRates:INR_TO_EUR"] = "0.011",
                ["ExchangeRates:EUR_TO_INR"] = "88"
            };

            IConfiguration configuration =
                new ConfigurationBuilder()
                    .AddInMemoryCollection(exchangeRates)
                    .Build();

            return new CurrencyConverterService(configuration);
        }

        [Fact]
        public void Convert_USD_To_INR_Should_Return_Correct_Result()
        {
            // Arrange
            var service = CreateService();

            // Act
            var result = service.Convert("USD", "INR", 100);

            // Assert
            result.ExchangeRate.Should().Be(74);
            result.ConvertedAmount.Should().Be(7400);
        }

        [Fact]
        public void Convert_INR_To_USD_Should_Return_Correct_Result()
        {
            var service = CreateService();

            var result = service.Convert("INR", "USD", 1000);

            result.ExchangeRate.Should().Be(0.013m);
            result.ConvertedAmount.Should().Be(13m);
        }

        [Fact]
        public void Convert_USD_To_EUR_Should_Return_Correct_Result()
        {
            var service = CreateService();

            var result = service.Convert("USD", "EUR", 100);

            result.ExchangeRate.Should().Be(0.85m);
            result.ConvertedAmount.Should().Be(85m);
        }

        [Fact]
        public void Convert_EUR_To_USD_Should_Return_Correct_Result()
        {
            var service = CreateService();

            var result = service.Convert("EUR", "USD", 100);

            result.ExchangeRate.Should().Be(1.18m);
            result.ConvertedAmount.Should().Be(118m);
        }

        [Fact]
        public void Convert_INR_To_EUR_Should_Return_Correct_Result()
        {
            var service = CreateService();

            var result = service.Convert("INR", "EUR", 1000);

            result.ExchangeRate.Should().Be(0.011m);
            result.ConvertedAmount.Should().Be(11m);
        }

        [Fact]
        public void Convert_EUR_To_INR_Should_Return_Correct_Result()
        {
            var service = CreateService();

            var result = service.Convert("EUR", "INR", 10);

            result.ExchangeRate.Should().Be(88m);
            result.ConvertedAmount.Should().Be(880m);
        }

        [Fact]
        public void Convert_Same_Currency_Should_Return_Original_Amount()
        {
            var service = CreateService();

            var result = service.Convert("USD", "USD", 100);

            result.ExchangeRate.Should().Be(1);
            result.ConvertedAmount.Should().Be(100);
        }

        [Fact]
        public void Convert_Same_Currency_LowerCase_Should_Return_Original_Amount()
        {
            var service = CreateService();

            var result = service.Convert("usd", "usd", 500);

            result.ExchangeRate.Should().Be(1);
            result.ConvertedAmount.Should().Be(500);
        }

        [Fact]
        public void Convert_Should_Be_Case_Insensitive()
        {
            var service = CreateService();

            var result = service.Convert("usd", "inr", 100);

            result.ExchangeRate.Should().Be(74);
            result.ConvertedAmount.Should().Be(7400);
        }

        [Fact]
        public void Convert_Mixed_Case_Should_Work()
        {
            var service = CreateService();

            var result = service.Convert("Usd", "InR", 10);

            result.ExchangeRate.Should().Be(74);
            result.ConvertedAmount.Should().Be(740);
        }

        [Fact]
        public void Convert_Zero_Amount_Should_Throw_Exception()
        {
            var service = CreateService();

            Action action = () =>
                service.Convert("USD", "INR", 0);

            action.Should()
                .Throw<ArgumentException>()
                .WithMessage("Amount must be greater than zero.*");
        }

        [Fact]
        public void Convert_Negative_Amount_Should_Throw_Exception()
        {
            var service = CreateService();

            Action action = () =>
                service.Convert("USD", "INR", -10);

            action.Should()
                .Throw<ArgumentException>()
                .WithMessage("Amount must be greater than zero.*");
        }

        [Fact]
        public void Convert_Unsupported_Currency_Should_Throw_Exception()
        {
            var service = CreateService();

            Action action = () =>
                service.Convert("GBP", "INR", 100);

            action.Should()
                .Throw<ArgumentException>()
                .WithMessage("*GBP_TO_INR*");
        }

        [Fact]
        public void Convert_Unsupported_Target_Currency_Should_Throw_Exception()
        {
            var service = CreateService();

            Action action = () =>
                service.Convert("USD", "JPY", 100);

            action.Should()
                .Throw<ArgumentException>()
                .WithMessage("*USD_TO_JPY*");
        }

        [Fact]
        public void Convert_When_Rate_Missing_From_Config_Should_Throw_Exception()
        {
            var service = CreateService(
                new Dictionary<string, string?>());

            Action action = () =>
                service.Convert("USD", "INR", 100);

            action.Should()
                .Throw<ArgumentException>()
                .WithMessage("*USD_TO_INR*");
        }

        [Fact]
        public void Convert_Should_Use_Environment_Variable_When_Present()
        {
            try
            {
                Environment.SetEnvironmentVariable(
                    "USD_TO_INR",
                    "81");

                var service = CreateService();

                var result =
                    service.Convert("USD", "INR", 100);

                result.ExchangeRate.Should().Be(81);
                result.ConvertedAmount.Should().Be(8100);
            }
            finally
            {
                Environment.SetEnvironmentVariable(
                    "USD_TO_INR",
                    null);
            }
        }

        [Fact]
        public void Convert_Should_Prefer_Environment_Variable_Over_Config()
        {
            try
            {
                Environment.SetEnvironmentVariable(
                    "USD_TO_INR",
                    "90");

                var service = CreateService(
                    new Dictionary<string, string?>
                    {
                        ["ExchangeRates:USD_TO_INR"] = "74"
                    });

                var result =
                    service.Convert("USD", "INR", 100);

                result.ExchangeRate.Should().Be(90);
                result.ConvertedAmount.Should().Be(9000);
            }
            finally
            {
                Environment.SetEnvironmentVariable(
                    "USD_TO_INR",
                    null);
            }
        }

        [Fact]
        public void Convert_Large_Amount_Should_Return_Correct_Result()
        {
            var service = CreateService();

            var result =
                service.Convert(
                    "USD",
                    "INR",
                    1_000_000);

            result.ConvertedAmount
                .Should()
                .Be(74_000_000);
        }

        [Fact]
        public void Convert_Decimal_Amount_Should_Return_Correct_Result()
        {
            var service = CreateService();

            var result =
                service.Convert(
                    "USD",
                    "INR",
                    123.45m);

            result.ExchangeRate.Should().Be(74m);
            result.ConvertedAmount.Should().Be(9135.30m);
        }

        [Fact]
        public void Convert_Should_Return_Response_Object()
        {
            var service = CreateService();

            var result =
                service.Convert(
                    "USD",
                    "INR",
                    100);

            result.Should().NotBeNull();
            result.Should().BeOfType<ConvertResponse>();
        }
    }
}
