namespace ExchangeRateAPI.Services.Interfaces
{
    public interface IFrankfurterService
    {
        Task<Dictionary<string, decimal>?> GetLatestRatesAsync(string baseCurrency = "EUR");
        Task<Dictionary<string, decimal>?> GetHistoricalRatesAsync(DateTime date, string baseCurrency = "EUR");
        Task<Dictionary<DateTime, Dictionary<string, decimal>>?> GetTimeSeriesAsync(
            DateTime startDate,
            DateTime endDate,
            string baseCurrency = "EUR");
        Task<decimal?> ConvertCurrencyAsync(
            decimal amount,
            string fromCurrency,
            string toCurrency,
            DateTime? date = null);
    }
}