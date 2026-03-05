using System.Net.Http.Json;
using ExchangeRateAPI.Services.Interfaces;

namespace ExchangeRateAPI.Services
{
    public class FrankfurterService : IFrankfurterService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl = "https://api.frankfurter.app";

        public FrankfurterService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Dictionary<string, decimal>?> GetLatestRatesAsync(string baseCurrency = "EUR")
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/latest?from={baseCurrency}");
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<FrankfurterResponse>();
                return result?.Rates;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching latest rates: {ex.Message}");
                return null;
            }
        }

        public async Task<Dictionary<string, decimal>?> GetHistoricalRatesAsync(DateTime date, string baseCurrency = "EUR")
        {
            try
            {
                var formattedDate = date.ToString("yyyy-MM-dd");
                var response = await _httpClient.GetAsync($"{_baseUrl}/{formattedDate}?from={baseCurrency}");
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<FrankfurterResponse>();
                return result?.Rates;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching historical rates: {ex.Message}");
                return null;
            }
        }

        public async Task<Dictionary<DateTime, Dictionary<string, decimal>>?> GetTimeSeriesAsync(
            DateTime startDate,
            DateTime endDate,
            string baseCurrency = "EUR")
        {
            try
            {
                var start = startDate.ToString("yyyy-MM-dd");
                var end = endDate.ToString("yyyy-MM-dd");

                var response = await _httpClient.GetAsync(
                    $"{_baseUrl}/{start}..{end}?from={baseCurrency}");
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<FrankfurterTimeSeriesResponse>();
                return result?.Rates;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching time series: {ex.Message}");
                return null;
            }
        }

        public async Task<decimal?> ConvertCurrencyAsync(
            decimal amount,
            string fromCurrency,
            string toCurrency,
            DateTime? date = null)
        {
            try
            {
                var endpoint = date.HasValue
                    ? $"{_baseUrl}/{date.Value.ToString("yyyy-MM-dd")}?from={fromCurrency}&to={toCurrency}"
                    : $"{_baseUrl}/latest?from={fromCurrency}&to={toCurrency}";

                var response = await _httpClient.GetAsync(endpoint);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<FrankfurterResponse>();

                if (result?.Rates != null && result.Rates.TryGetValue(toCurrency, out var rate))
                {
                    return amount * rate;
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error converting currency: {ex.Message}");
                return null;
            }
        }

        // Clases auxiliares para deserialización
        private class FrankfurterResponse
        {
            public DateTime Date { get; set; }
            public string Base { get; set; } = string.Empty;
            public Dictionary<string, decimal>? Rates { get; set; }
        }

        private class FrankfurterTimeSeriesResponse
        {
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public string Base { get; set; } = string.Empty;
            public Dictionary<DateTime, Dictionary<string, decimal>>? Rates { get; set; }
        }
    }
}