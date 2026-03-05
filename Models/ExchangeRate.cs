using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExchangeRateAPI.Models
{
    public class ExchangeRate
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string BaseCurrency { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string TargetCurrency { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,6)")]
        public decimal Rate { get; set; }

        [Required]
        public DateTime Date { get; set; }

        // Navigation properties
        [ForeignKey("BaseCurrency")]
        public Currency? BaseCurrencyNavigation { get; set; }

        [ForeignKey("TargetCurrency")]
        public Currency? TargetCurrencyNavigation { get; set; }
    }
}