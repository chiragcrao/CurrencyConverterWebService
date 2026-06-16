using CurrencyConverterBusinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyConverterWebService.Controllers
{
    [ApiController]
    [Route("")]
    public class CurrencyController : ControllerBase
    {
        private readonly ICurrencyConverterService _service;
        private readonly ILogger<CurrencyController> _logger;

        public CurrencyController(
        ICurrencyConverterService service,
        ILogger<CurrencyController> logger)
        {
            _service = service;
            _logger = logger;
        }
        //API To Convert the Currency
        [HttpGet("convert")]
        public IActionResult Convert(string sourceCurrency,string targetCurrency,decimal amount)
        {
            try
            {
                var result =
                    _service.Convert(
                        sourceCurrency,
                        targetCurrency,
                        amount);

                _logger.LogInformation(
                    "Converted {Amount} {Source} to {Target}",
                    amount,
                    sourceCurrency,
                    targetCurrency);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex.Message);

                return BadRequest(new
                {
                    error = ex.Message
                });
            }
        }
    }
}
