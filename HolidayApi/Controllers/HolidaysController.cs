using HolidayApi.Services;
using HolidayApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace HolidayApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HolidaysController : ControllerBase
    {
        private readonly HolidayService _holidayService;
        public HolidaysController(HolidayService holidayService)
        {
            _holidayService = holidayService;
        }

        /// <summary>
        /// Fetches and saves holidays for a given country and year.
        /// </summary>
        /// <param name="countryCode">Country code (e.g., NL, BE)</param>
        /// <param name="year">Year (e.g., 2024)</param>
        /// <returns>List of holidays</returns>
        [HttpGet("fetch")]
        public async Task<ActionResult<List<Holiday>>> FetchAndSaveHolidays([FromQuery] string countryCode, [FromQuery] int year)
        {
            var holidays = await _holidayService.FetchAndSaveHolidaysAsync(countryCode, year);
            return Ok(holidays);
        }

        /// <summary>
        /// Imports holidays for a list of countries and years.
        /// </summary>
        /// <param name="request">Request containing countries and years</param>
        /// <returns>Dictionary with country-year as key and list of holidays as value</returns>
        [HttpPost("import")]
        public async Task<ActionResult<Dictionary<string, List<Holiday>>>> ImportHolidays([FromBody] ImportHolidaysRequest request)
        {
            var result = new Dictionary<string, List<Holiday>>();
            foreach (var country in request.Countries)
            {
                foreach (var year in request.Years)
                {
                    var holidays = await _holidayService.FetchAndSaveHolidaysAsync(country, year);
                    result[$"{country}-{year}"] = holidays;
                }
            }
            return Ok(result);
        }

        /// <summary>
        /// Returns the last celebrated 3 holidays (date and name) for a given country from the database.
        /// </summary>
        /// <param name="countryCode">Country code (e.g., NL, BE)</param>
        /// <returns>List of last 3 holidays (date and name)</returns>
        [HttpGet("last3")]
        public async Task<ActionResult<List<object>>> GetLast3Holidays([FromQuery] string countryCode)
        {
            var holidays = await _holidayService.GetLast3HolidaysAsync(countryCode);
            return Ok(holidays);
        }

        /// <summary>
        /// Returns, for each country, the number of public holidays not falling on weekends for a given year, sorted descending.
        /// </summary>
        /// <param name="request">Request containing year and countries</param>
        /// <returns>List of countryCode and count, sorted descending</returns>
        [HttpPost("nonweekend-count")]
        public async Task<ActionResult<List<object>>> GetNonWeekendHolidayCounts([FromBody] NonWeekendCountRequest request)
        {
            var results = await _holidayService.GetNonWeekendHolidayCountsAsync(request.Countries, request.Year);
            var response = results.Select(x => new { CountryCode = x.CountryCode, Count = x.Count }).ToList<object>();
            return Ok(response);
        }

        /// <summary>
        /// Returns deduplicated list of dates celebrated in both countries for a given year (date + local names).
        /// </summary>
        /// <param name="year">Year (e.g., 2024)</param>
        /// <param name="countryCode1">First country code</param>
        /// <param name="countryCode2">Second country code</param>
        /// <returns>List of dates and local names</returns>
        [HttpGet("common-dates")]
        public async Task<ActionResult<List<object>>> GetCommonHolidayDates([FromQuery] int year, [FromQuery] string countryCode1, [FromQuery] string countryCode2)
        {
            var result = await _holidayService.GetCommonHolidayDatesAsync(countryCode1, countryCode2, year);
            var response = result.Select(x => new { Date = x.Date, LocalNames = x.LocalNames }).ToList<object>();
            return Ok(response);
        }
    }
}
