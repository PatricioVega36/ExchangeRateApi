namespace ExchangeRateAPI.DTOs.Response
{
    public class MinMaxResponse
    {
        public string BaseCurrency { get; set; } = string.Empty;
        public string TargetCurrency { get; set; } = string.Empty;
        public decimal MinRate { get; set; }
        public decimal MaxRate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
