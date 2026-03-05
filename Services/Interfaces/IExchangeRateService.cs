using ExchangeRateAPI.Models;
using ExchangeRateAPI.DTOs.Request;
using ExchangeRateAPI.DTOs.Response;
using System.Collections.Generic;

namespace ExchangeRateAPI.Services.Interfaces
{
    public interface IExchangeRateService
    {
        Task<IEnumerable<ExchangeRateDto>> GetAllRatesAsync();
        Task<ExchangeRateDto?> GetRateByIdAsync(int id);
        Task<IEnumerable<ExchangeRateDto>> GetRatesByBaseCurrencyAsync(string baseCurrency);
        Task<ExchangeRateDto> CreateRateAsync(ExchangeRateCreateDto dto);
        Task<ExchangeRateDto?> UpdateRateAsync(int id, ExchangeRateUpdateDto dto);
        Task<bool> DeleteRateAsync(int id);
        Task<bool> DeleteRatesByBaseCurrencyAsync(string baseCurrency);
        Task<AverageRateResponse?> GetAverageRateAsync(string baseCurrency, string targetCurrency, DateTime startDate, DateTime endDate);
        Task<MinMaxResponse?> GetMinMaxRateAsync(string baseCurrency, string targetCurrency, DateTime startDate, DateTime endDate);
        Task<bool> SyncLatestRatesAsync(string baseCurrency = "EUR");
        Task<bool> SyncHistoricalRatesAsync(DateTime date, string baseCurrency = "EUR");
        Task<bool> UpdateRatesByBaseCurrencyAsync(string baseCurrency, List<CurrencyRateUpdateDto> updates); // <-- NUEVO
    }
}