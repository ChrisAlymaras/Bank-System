using OnlineBankingApplication.Services;
using Microsoft.AspNetCore.Mvc;

namespace OnlineBankingApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CurrencyController : Controller
    {
        private readonly ICurrencyService _currencyService;

        public CurrencyController(ICurrencyService currencyService)
        {
            _currencyService = currencyService;
        }

        
        [HttpGet("GetRates")]
        public async Task<IActionResult> GetRates() // action GetRates, available to every user not authorized
        {
            var rates = await _currencyService.GetRatesAsync();

            if (rates == null)
                return StatusCode(503,"System not available try again later");
            
            return Ok(rates);
        }
    }
}
