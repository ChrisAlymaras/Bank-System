namespace OnlineBankingApplication.Models
{
    public class ExchangeRates
    {
        public bool Success { get; set; }

        // every coin name has an exchange rate so is suitable to save rates in a dictionary
        public Dictionary<string, decimal> Rates { get; set; } = new Dictionary<string, decimal>();
    }
}
