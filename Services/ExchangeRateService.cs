using ExchangeRateAPI.Data;
using ExchangeRateAPI.Models;
using ExchangeRateAPI.DTOs.Request;
using ExchangeRateAPI.DTOs.Response;
using ExchangeRateAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ExchangeRateAPI.Services
{
    public class ExchangeRateService : IExchangeRateService
    {
        private readonly AppDbContext _context;
        private readonly IFrankfurterService _frankfurterService;

        public ExchangeRateService(
            AppDbContext context,
            IFrankfurterService frankfurterService)
        {
            _context = context;
            _frankfurterService = frankfurterService;
        }

        public async Task<IEnumerable<ExchangeRateDto>> GetAllRatesAsync()
        {
            var rates = await _context.ExchangeRates
                .Include(r => r.BaseCurrencyNavigation)
                .Include(r => r.TargetCurrencyNavigation)
                .ToListAsync();

            return rates.Select(r => new ExchangeRateDto
            {
                Id = r.Id,
                BaseCurrency = r.BaseCurrency,
                TargetCurrency = r.TargetCurrency,
                Rate = r.Rate,
                Date = r.Date
            });
        }

        public async Task<ExchangeRateDto?> GetRateByIdAsync(int id)
        {
            var rate = await _context.ExchangeRates.FindAsync(id);
            if (rate == null) return null;

            return new ExchangeRateDto
            {
                Id = rate.Id,
                BaseCurrency = rate.BaseCurrency,
                TargetCurrency = rate.TargetCurrency,
                Rate = rate.Rate,
                Date = rate.Date
            };
        }

        public async Task<IEnumerable<ExchangeRateDto>> GetRatesByBaseCurrencyAsync(string baseCurrency)
        {
            var rates = await _context.ExchangeRates
                .Where(r => r.BaseCurrency == baseCurrency)
                .ToListAsync();

            return rates.Select(r => new ExchangeRateDto
            {
                Id = r.Id,
                BaseCurrency = r.BaseCurrency,
                TargetCurrency = r.TargetCurrency,
                Rate = r.Rate,
                Date = r.Date
            });
        }

        public async Task<ExchangeRateDto> CreateRateAsync(ExchangeRateCreateDto dto)
        {
            // Verificar si la moneda base existe
            var baseCurrency = await _context.Currencies
                .FirstOrDefaultAsync(c => c.Symbol == dto.BaseCurrency);

            if (baseCurrency == null)
            {
                baseCurrency = new Currency
                {
                    Symbol = dto.BaseCurrency,
                    Name = dto.BaseCurrency
                };
                _context.Currencies.Add(baseCurrency);
                await _context.SaveChangesAsync();
            }

            // Verificar si la moneda objetivo existe
            var targetCurrency = await _context.Currencies
                .FirstOrDefaultAsync(c => c.Symbol == dto.TargetCurrency);

            if (targetCurrency == null)
            {
                targetCurrency = new Currency
                {
                    Symbol = dto.TargetCurrency,
                    Name = dto.TargetCurrency
                };
                _context.Currencies.Add(targetCurrency);
                await _context.SaveChangesAsync();
            }

            var exchangeRate = new ExchangeRate
            {
                BaseCurrency = dto.BaseCurrency,
                TargetCurrency = dto.TargetCurrency,
                Rate = dto.Rate,
                Date = dto.Date
            };

            _context.ExchangeRates.Add(exchangeRate);
            await _context.SaveChangesAsync();

            return new ExchangeRateDto
            {
                Id = exchangeRate.Id,
                BaseCurrency = exchangeRate.BaseCurrency,
                TargetCurrency = exchangeRate.TargetCurrency,
                Rate = exchangeRate.Rate,
                Date = exchangeRate.Date
            };
        }

        public async Task<ExchangeRateDto?> UpdateRateAsync(int id, ExchangeRateUpdateDto dto)
        {
            var rate = await _context.ExchangeRates.FindAsync(id);
            if (rate == null) return null;

            rate.Rate = dto.Rate;
            await _context.SaveChangesAsync();

            return new ExchangeRateDto
            {
                Id = rate.Id,
                BaseCurrency = rate.BaseCurrency,
                TargetCurrency = rate.TargetCurrency,
                Rate = rate.Rate,
                Date = rate.Date
            };
        }

        public async Task<bool> DeleteRateAsync(int id)
        {
            var rate = await _context.ExchangeRates.FindAsync(id);
            if (rate == null) return false;

            _context.ExchangeRates.Remove(rate);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteRatesByBaseCurrencyAsync(string baseCurrency)
        {
            var rates = await _context.ExchangeRates
                .Where(r => r.BaseCurrency == baseCurrency)
                .ToListAsync();

            if (!rates.Any()) return false;

            _context.ExchangeRates.RemoveRange(rates);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<AverageRateResponse?> GetAverageRateAsync(
            string baseCurrency,
            string targetCurrency,
            DateTime startDate,
            DateTime endDate)
        {
            var rates = await _context.ExchangeRates
                .Where(r => r.BaseCurrency == baseCurrency &&
                           r.TargetCurrency == targetCurrency &&
                           r.Date >= startDate &&
                           r.Date <= endDate)
                .ToListAsync();

            if (!rates.Any()) return null;

            var average = rates.Average(r => r.Rate);

            return new AverageRateResponse
            {
                BaseCurrency = baseCurrency,
                TargetCurrency = targetCurrency,
                AverageRate = average,
                StartDate = startDate,
                EndDate = endDate
            };
        }

        public async Task<MinMaxResponse?> GetMinMaxRateAsync(
            string baseCurrency,
            string targetCurrency,
            DateTime startDate,
            DateTime endDate)
        {
            var rates = await _context.ExchangeRates
                .Where(r => r.BaseCurrency == baseCurrency &&
                           r.TargetCurrency == targetCurrency &&
                           r.Date >= startDate &&
                           r.Date <= endDate)
                .ToListAsync();

            if (!rates.Any()) return null;

            return new MinMaxResponse
            {
                BaseCurrency = baseCurrency,
                TargetCurrency = targetCurrency,
                MinRate = rates.Min(r => r.Rate),
                MaxRate = rates.Max(r => r.Rate),
                StartDate = startDate,
                EndDate = endDate
            };
        }

        public async Task<bool> SyncLatestRatesAsync(string baseCurrency = "EUR")
        {
            var rates = await _frankfurterService.GetLatestRatesAsync(baseCurrency);
            if (rates == null) return false;

            var date = DateTime.UtcNow.Date;

            foreach (var (targetCurrency, rate) in rates)
            {
                // Verificar si la moneda base existe
                var baseCurr = await _context.Currencies
                    .FirstOrDefaultAsync(c => c.Symbol == baseCurrency);

                if (baseCurr == null)
                {
                    baseCurr = new Currency { Symbol = baseCurrency, Name = baseCurrency };
                    _context.Currencies.Add(baseCurr);
                    await _context.SaveChangesAsync();
                }

                // Verificar si la moneda objetivo existe
                var targetCurr = await _context.Currencies
                    .FirstOrDefaultAsync(c => c.Symbol == targetCurrency);

                if (targetCurr == null)
                {
                    targetCurr = new Currency { Symbol = targetCurrency, Name = targetCurrency };
                    _context.Currencies.Add(targetCurr);
                    await _context.SaveChangesAsync();
                }

                // Verificar si ya existe la tasa
                var existing = await _context.ExchangeRates
                    .FirstOrDefaultAsync(r => r.BaseCurrency == baseCurrency &&
                                             r.TargetCurrency == targetCurrency &&
                                             r.Date.Date == date);

                if (existing == null)
                {
                    _context.ExchangeRates.Add(new ExchangeRate
                    {
                        BaseCurrency = baseCurrency,
                        TargetCurrency = targetCurrency,
                        Rate = rate,
                        Date = date
                    });
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SyncHistoricalRatesAsync(DateTime date, string baseCurrency = "EUR")
        {
            var rates = await _frankfurterService.GetHistoricalRatesAsync(date, baseCurrency);
            if (rates == null) return false;

            foreach (var (targetCurrency, rate) in rates)
            {
                // Verificar si la moneda base existe
                var baseCurr = await _context.Currencies
                    .FirstOrDefaultAsync(c => c.Symbol == baseCurrency);

                if (baseCurr == null)
                {
                    baseCurr = new Currency { Symbol = baseCurrency, Name = baseCurrency };
                    _context.Currencies.Add(baseCurr);
                    await _context.SaveChangesAsync();
                }

                // Verificar si la moneda objetivo existe
                var targetCurr = await _context.Currencies
                    .FirstOrDefaultAsync(c => c.Symbol == targetCurrency);

                if (targetCurr == null)
                {
                    targetCurr = new Currency { Symbol = targetCurrency, Name = targetCurrency };
                    _context.Currencies.Add(targetCurr);
                    await _context.SaveChangesAsync();
                }

                // Verificar si ya existe la tasa
                var existing = await _context.ExchangeRates
                    .FirstOrDefaultAsync(r => r.BaseCurrency == baseCurrency &&
                                             r.TargetCurrency == targetCurrency &&
                                             r.Date.Date == date.Date);

                if (existing == null)
                {
                    _context.ExchangeRates.Add(new ExchangeRate
                    {
                        BaseCurrency = baseCurrency,
                        TargetCurrency = targetCurrency,
                        Rate = rate,
                        Date = date.Date
                    });
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<bool> UpdateRatesByBaseCurrencyAsync(string baseCurrency, List<CurrencyRateUpdateDto> updates)
        {
            if (updates == null || !updates.Any())
                return false;

            var today = DateTime.UtcNow.Date;
            var anyUpdated = false;

            foreach (var update in updates)
            {
                // Buscar tasa existente para hoy con esta moneda objetivo
                var rate = await _context.ExchangeRates
                    .FirstOrDefaultAsync(r => r.BaseCurrency == baseCurrency &&
                                             r.TargetCurrency == update.TargetCurrency &&
                                             r.Date.Date == today);

                if (rate != null)
                {
                    rate.Rate = update.Rate;
                    anyUpdated = true;
                }
                else
                {
                    // Si no existe, crear una nueva tasa para hoy
                    var baseCurr = await _context.Currencies
                        .FirstOrDefaultAsync(c => c.Symbol == baseCurrency);

                    if (baseCurr == null)
                    {
                        baseCurr = new Currency { Symbol = baseCurrency, Name = baseCurrency };
                        _context.Currencies.Add(baseCurr);
                        await _context.SaveChangesAsync();
                    }

                    var targetCurr = await _context.Currencies
                        .FirstOrDefaultAsync(c => c.Symbol == update.TargetCurrency);

                    if (targetCurr == null)
                    {
                        targetCurr = new Currency { Symbol = update.TargetCurrency, Name = update.TargetCurrency };
                        _context.Currencies.Add(targetCurr);
                        await _context.SaveChangesAsync();
                    }

                    _context.ExchangeRates.Add(new ExchangeRate
                    {
                        BaseCurrency = baseCurrency,
                        TargetCurrency = update.TargetCurrency,
                        Rate = update.Rate,
                        Date = today
                    });
                    anyUpdated = true;
                }
            }

            if (anyUpdated)
            {
                await _context.SaveChangesAsync();
            }

            return anyUpdated;
        }
    }
}