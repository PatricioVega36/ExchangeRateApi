using ExchangeRateAPI.DTOs.Request;
using ExchangeRateAPI.DTOs.Response;
using ExchangeRateAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExchangeRateAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExchangeRatesController : ControllerBase
    {
        private readonly IExchangeRateService _exchangeRateService;
        private readonly IFrankfurterService _frankfurterService;

        public ExchangeRatesController(
            IExchangeRateService exchangeRateService,
            IFrankfurterService frankfurterService)
        {
            _exchangeRateService = exchangeRateService;
            _frankfurterService = frankfurterService;
        }

        /// <summary>
        /// Obtener todas las tasas de cambio almacenadas
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllRates()
        {
            var rates = await _exchangeRateService.GetAllRatesAsync();
            return Ok(rates);
        }

        /// <summary>
        /// Obtener una tasa de cambio por ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRateById(int id)
        {
            var rate = await _exchangeRateService.GetRateByIdAsync(id);
            if (rate == null)
                return NotFound();

            return Ok(rate);
        }

        /// <summary>
        /// Obtener tasas de cambio por moneda base
        /// </summary>
        [HttpGet("currency/{baseCurrency}")]
        public async Task<IActionResult> GetRatesByBaseCurrency(string baseCurrency)
        {
            var rates = await _exchangeRateService.GetRatesByBaseCurrencyAsync(baseCurrency);
            return Ok(rates);
        }

        /// <summary>
        /// Crear una nueva tasa de cambio
        /// </summary>
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateRate([FromBody] ExchangeRateCreateDto dto)
        {
            var createdRate = await _exchangeRateService.CreateRateAsync(dto);
            return CreatedAtAction(nameof(GetRateById), new { id = createdRate.Id }, createdRate);
        }

        /// <summary>
        /// Actualizar una tasa de cambio existente
        /// </summary>
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRate(int id, [FromBody] ExchangeRateUpdateDto dto)
        {
            var updatedRate = await _exchangeRateService.UpdateRateAsync(id, dto);
            if (updatedRate == null)
                return NotFound();

            return Ok(updatedRate);
        }


        /// <summary>
        /// Actualizar múltiples tasas de cambio por moneda base para el día actual
        /// </summary>
        [Authorize]
        [HttpPut("currency/{baseCurrency}")]
        public async Task<IActionResult> UpdateRatesByBaseCurrency(
            string baseCurrency,
            [FromBody] List<CurrencyRateUpdateDto> updates)
        {
            if (updates == null || !updates.Any())
                return BadRequest(new { message = "Debe proporcionar al menos una actualización de tasa" });

            var result = await _exchangeRateService.UpdateRatesByBaseCurrencyAsync(baseCurrency, updates);

            if (!result)
                return NotFound(new { message = "No se encontraron tasas para actualizar" });

            return Ok(new { message = "Tasas actualizadas correctamente", updatedCount = updates.Count });
        }

        ///// <summary>
        ///// Actualizar tasas de cambio por moneda base
        ///// </summary>
        //[Authorize]
        //[HttpPut("currency/{baseCurrency}")]
        //public async Task<IActionResult> UpdateRatesByBaseCurrency(string baseCurrency, [FromBody] List<ExchangeRateUpdateDto> dtos)
        //{
        //    // Esta implementación sería más compleja
        //    return StatusCode(501, "Not implemented");
        //}



        /// <summary>
        /// Eliminar una tasa de cambio por ID
        /// </summary>
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRate(int id)
        {
            var result = await _exchangeRateService.DeleteRateAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }

        /// <summary>
        /// Eliminar tasas de cambio por moneda base
        /// </summary>
        [Authorize]
        [HttpDelete("currency/{baseCurrency}")]
        public async Task<IActionResult> DeleteRatesByBaseCurrency(string baseCurrency)
        {
            var result = await _exchangeRateService.DeleteRatesByBaseCurrencyAsync(baseCurrency);
            if (!result)
                return NotFound();

            return NoContent();
        }

        /// <summary>
        /// Obtener tasa de cambio promedio en un rango de fechas
        /// </summary>
        [HttpGet("average")]
        public async Task<IActionResult> GetAverageRate(
            [FromQuery] string baseCurrency,
            [FromQuery] string targetCurrency,
            [FromQuery] DateTime start,
            [FromQuery] DateTime end)
        {
            var result = await _exchangeRateService.GetAverageRateAsync(baseCurrency, targetCurrency, start, end);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Obtener tasas de cambio mínima y máxima en un rango de fechas
        /// </summary>
        [HttpGet("minmax")]
        public async Task<IActionResult> GetMinMaxRate(
            [FromQuery] string baseCurrency,
            [FromQuery] string targetCurrency,
            [FromQuery] DateTime start,
            [FromQuery] DateTime end)
        {
            var result = await _exchangeRateService.GetMinMaxRateAsync(baseCurrency, targetCurrency, start, end);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Sincronizar tasas de cambio más recientes desde Frankfurter
        /// </summary>
        [Authorize]
        [HttpPost("sync/latest")]
        public async Task<IActionResult> SyncLatestRates([FromQuery] string baseCurrency = "EUR")
        {
            var result = await _exchangeRateService.SyncLatestRatesAsync(baseCurrency);
            if (!result)
                return BadRequest("Failed to sync rates");

            return Ok(new { message = "Rates synced successfully" });
        }

        /// <summary>
        /// Sincronizar tasas de cambio históricas desde Frankfurter
        /// </summary>
        [Authorize]
        [HttpPost("sync/historical")]
        public async Task<IActionResult> SyncHistoricalRates(
            [FromQuery] DateTime date,
            [FromQuery] string baseCurrency = "EUR")
        {
            var result = await _exchangeRateService.SyncHistoricalRatesAsync(date, baseCurrency);
            if (!result)
                return BadRequest("Failed to sync rates");

            return Ok(new { message = "Historical rates synced successfully" });
        }

        /// <summary>
        /// Obtener tasas de cambio más recientes desde Frankfurter (sin guardar)
        /// </summary>
        [HttpGet("frankfurter/latest")]
        public async Task<IActionResult> GetFrankfurterLatest([FromQuery] string baseCurrency = "EUR")
        {
            var rates = await _frankfurterService.GetLatestRatesAsync(baseCurrency);
            if (rates == null)
                return BadRequest("Failed to fetch rates from Frankfurter");

            return Ok(new { baseCurrency, date = DateTime.UtcNow.Date, rates });
        }

        /// <summary>
        /// Obtener tasas de cambio históricas desde Frankfurter (sin guardar)
        /// </summary>
        [HttpGet("frankfurter/historical")]
        public async Task<IActionResult> GetFrankfurterHistorical(
            [FromQuery] DateTime date,
            [FromQuery] string baseCurrency = "EUR")
        {
            var rates = await _frankfurterService.GetHistoricalRatesAsync(date, baseCurrency);
            if (rates == null)
                return BadRequest("Failed to fetch rates from Frankfurter");

            return Ok(new { baseCurrency, date, rates });
        }

        /// <summary>
        /// Convertir moneda usando Frankfurter
        /// </summary>
        [HttpGet("frankfurter/convert")]
        public async Task<IActionResult> ConvertCurrency(
            [FromQuery] decimal amount,
            [FromQuery] string from,
            [FromQuery] string to,
            [FromQuery] DateTime? date = null)
        {
            var result = await _frankfurterService.ConvertCurrencyAsync(amount, from, to, date);
            if (result == null)
                return BadRequest("Failed to convert currency");

            return Ok(new { amount, from, to, date = date ?? DateTime.UtcNow.Date, result });
        }
    }
}