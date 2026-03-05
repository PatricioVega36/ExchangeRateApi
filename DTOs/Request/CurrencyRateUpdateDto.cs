// DTOs/Request/CurrencyRateUpdateDto.cs
namespace ExchangeRateAPI.DTOs.Request
{
    public class CurrencyRateUpdateDto
    {
        public string TargetCurrency { get; set; } = string.Empty;
        public decimal Rate { get; set; }
    }
}