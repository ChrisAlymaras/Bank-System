using OnlineBankingApplication.Models;

namespace OnlineBankingApplication.Services
{
    public interface ICurrencyService
    {
        Task<ExchangeRates?> GetRatesAsync();
    }
}
