using Microsoft.EntityFrameworkCore;
using OnlineBankingApplication.Areas.Identity.Data;
using OnlineBankingApplication.Models;
using System.Text.Json;

namespace OnlineBankingApplication.Services
{
    public class CurrencyService: ICurrencyService
    {
        private readonly HttpClient _httpClient; // use http client to send requests to fixer io endpoints
        private readonly IConfiguration _config; // config is used to retreive api key for fixer io
        private readonly AppDbContext _context; // include database to retreive other currencies except dollar
        public CurrencyService(HttpClient httpClient,
            IConfiguration config,
            AppDbContext context)
        {
            _httpClient = httpClient;   
            _config = config;
            _context = context;
        }
        public async Task<ExchangeRates?> GetRatesAsync()
        {
            // import all rates from database
            var databaseRates = await _context.Currency.FirstOrDefaultAsync();


            // import Api Key from appsettings.json file and set url to import USD
            string apiKey = _config["FixerApi:ApiKey"] ?? throw new InvalidOperationException("Api key missing from appsettings.json!");
            string url = $"http://data.fixer.io/api/latest?access_key={apiKey}&symbols=USD";

            // declare a usdRate variable and a boolean to check request success
            decimal apiUsdRate = 0;
            bool apiSuccess = false;

            try
            {
                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    // make response in json format
                    var jsonString = await response.Content.ReadAsStringAsync();
                    var apiResult =  JsonSerializer.Deserialize<ExchangeRates>(jsonString, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if(apiResult != null && apiResult.Rates.ContainsKey("USD"))
                    {
                        apiUsdRate = apiResult.Rates["USD"];
                        apiSuccess = true;
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Could not connect to fixer io: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error occured: {ex.Message}");
            }

            // set rates for every coin in our dictionary
            var finalRates = new ExchangeRates
            {
                Success = true,
                Rates = new Dictionary<string, decimal>()
            };

            if (databaseRates != null)
            {
                finalRates.Rates.Add("AUD", databaseRates.AUD);
                finalRates.Rates.Add("CHF", databaseRates.CHF);
                finalRates.Rates.Add("GBP", databaseRates.GBP);

                // if API worked add a new dollar rate or keep previus
                finalRates.Rates.Add("USD", apiSuccess ? apiUsdRate : databaseRates.USD);
            }
            else
            {
                // in case database is empty, store the USD rate that we already pulled
                if (apiSuccess) finalRates.Rates.Add("USD", apiUsdRate);
            }

            return finalRates; // in case of error return nothing
        }
    }
}
