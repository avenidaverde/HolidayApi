using HolidayApi.Data;
using HolidayApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Net.Http.Json;

namespace HolidayApi.Services
{
    public class HolidayService
    {
        private readonly HolidayDbContext _context;
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;
        public HolidayService(HolidayDbContext context, HttpClient httpClient, IMemoryCache cache)
        {
            _context = context;
            _httpClient = httpClient;
            _cache = cache;
        }

        public async Task<List<Holiday>> FetchAndSaveHolidaysAsync(string countryCode, int year)
        {
            string cacheKey = $"FetchAndSave_{countryCode}_{year}";
            if (_cache.TryGetValue(cacheKey, out List<Holiday> cached))
                return cached;

            var url = $"https://date.nager.at/api/v3/PublicHolidays/{year}/{countryCode}";
            var holidays = await _httpClient.GetFromJsonAsync<List<Holiday>>(url);
            if (holidays != null)
            {
                _context.Holidays.AddRange(holidays);
                await _context.SaveChangesAsync();
                _cache.Set(cacheKey, holidays, TimeSpan.FromHours(1));
            }
            return holidays ?? new List<Holiday>();
        }

        public async Task<List<object>> GetLast3HolidaysAsync(string countryCode)
        {
            string cacheKey = $"Last3_{countryCode}";
            if (_cache.TryGetValue(cacheKey, out List<object> cached))
                return cached;

            var holidays = await _context.Holidays
                .Where(h => h.CountryCode == countryCode)
                .OrderByDescending(h => h.Date)
                .Take(3)
                .Select(h => new { h.Date, h.Name })
                .Cast<object>()
                .ToListAsync();
            _cache.Set(cacheKey, holidays, TimeSpan.FromHours(1));
            return holidays;
        }

        public async Task<List<(string CountryCode, int Count)>> GetNonWeekendHolidayCountsAsync(List<string> countryCodes, int year)
        {
            string cacheKey = $"NonWeekendCounts_{string.Join("_", countryCodes)}_{year}";
            if (_cache.TryGetValue(cacheKey, out List<(string CountryCode, int Count)> cached))
                return cached;

            var holidays = await _context.Holidays
                .Where(h => countryCodes.Contains(h.CountryCode) && h.Date.Year == year)
                .ToListAsync();

            var results = holidays
                .Where(h => h.Date.DayOfWeek != DayOfWeek.Saturday && h.Date.DayOfWeek != DayOfWeek.Sunday)
                .GroupBy(h => h.CountryCode)
                .Select(g => (CountryCode: g.Key, Count: g.Count()))
                .OrderByDescending(x => x.Count)
                .ToList();

            _cache.Set(cacheKey, results, TimeSpan.FromHours(1));
            return results;
        }

        public async Task<List<(DateTime Date, List<string> LocalNames)>> GetCommonHolidayDatesAsync(string countryCode1, string countryCode2, int year)
        {
            string cacheKey = $"CommonDates_{countryCode1}_{countryCode2}_{year}";
            if (_cache.TryGetValue(cacheKey, out List<(DateTime Date, List<string> LocalNames)> cached))
                return cached;

            var holidays = await _context.Holidays
                .Where(h => (h.CountryCode == countryCode1 || h.CountryCode == countryCode2) && h.Date.Year == year)
                .Select(h => new { h.Date, h.LocalName, h.CountryCode })
                .ToListAsync();

            var grouped = holidays
                .GroupBy(h => h.Date)
                .Where(g => g.Select(h => h.CountryCode).Distinct().Count() == 2)
                .Select(g => (Date: g.Key, LocalNames: g.Select(h => h.LocalName).Distinct().ToList()))
                .OrderBy(x => x.Date)
                .ToList();

            _cache.Set(cacheKey, grouped, TimeSpan.FromHours(1));
            return grouped;
        }
    }
}
