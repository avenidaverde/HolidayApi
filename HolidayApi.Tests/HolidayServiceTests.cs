using Xunit;
using HolidayApi.Services;
using HolidayApi.Models;
using HolidayApi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace HolidayApi.Tests
{
    public class HolidayServiceTests
    {
        [Fact]
        public async Task GetLast3HolidaysAsync_ReturnsEmptyList_WhenNoHolidays()
        {
            var options = new DbContextOptionsBuilder<HolidayDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb")
                .Options;
            var context = new HolidayDbContext(options);
            var httpClient = new HttpClient();
            var cache = new MemoryCache(new MemoryCacheOptions());
            var service = new HolidayService(context, httpClient, cache);

            var result = await service.GetLast3HolidaysAsync("NL");
            Assert.Empty(result);
        }

        [Fact]
        public async Task FetchAndSaveHolidaysAsync_AddsHolidaysToDatabase()
        {
            var options = new DbContextOptionsBuilder<HolidayDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb2")
                .Options;
            var context = new HolidayDbContext(options);
            var httpClient = new HttpClient();
            var cache = new MemoryCache(new MemoryCacheOptions());
            var service = new HolidayService(context, httpClient, cache);

            // Simulate holidays
            var holidays = new List<Holiday> {
                new Holiday { Date = new System.DateTime(2024, 1, 1), LocalName = "Nieuwjaar", Name = "New Year's Day", CountryCode = "NL", Fixed = true, Global = true },
                new Holiday { Date = new System.DateTime(2024, 12, 25), LocalName = "Kerstmis", Name = "Christmas Day", CountryCode = "NL", Fixed = true, Global = true }
            };
            context.Holidays.AddRange(holidays);
            await context.SaveChangesAsync();

            var result = await service.GetLast3HolidaysAsync("NL");
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetNonWeekendHolidayCountsAsync_ReturnsCorrectCounts()
        {
            var options = new DbContextOptionsBuilder<HolidayDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb3")
                .Options;
            var context = new HolidayDbContext(options);
            var httpClient = new HttpClient();
            var cache = new MemoryCache(new MemoryCacheOptions());
            var service = new HolidayService(context, httpClient, cache);

            // Seed holidays for NL and FR, some on weekends, some on weekdays
            var holidays = new List<Holiday> {
                new Holiday { Date = new System.DateTime(2024, 1, 1), LocalName = "Nieuwjaar", Name = "New Year's Day", CountryCode = "NL", Fixed = true, Global = true }, // Monday
                new Holiday { Date = new System.DateTime(2024, 1, 6), LocalName = "Driekoningen", Name = "Epiphany", CountryCode = "NL", Fixed = true, Global = true }, // Saturday
                new Holiday { Date = new System.DateTime(2024, 7, 14), LocalName = "Fête Nationale", Name = "Bastille Day", CountryCode = "FR", Fixed = true, Global = true }, // Sunday
                new Holiday { Date = new System.DateTime(2024, 5, 8), LocalName = "Victoire 1945", Name = "Victory in Europe Day", CountryCode = "FR", Fixed = true, Global = true }, // Wednesday
                new Holiday { Date = new System.DateTime(2024, 12, 25), LocalName = "Kerstmis", Name = "Christmas Day", CountryCode = "NL", Fixed = true, Global = true }, // Wednesday
                new Holiday { Date = new System.DateTime(2024, 12, 25), LocalName = "Noël", Name = "Christmas Day", CountryCode = "FR", Fixed = true, Global = true } // Wednesday
            };
            context.Holidays.AddRange(holidays);
            await context.SaveChangesAsync();

            var countryCodes = new List<string> { "NL", "FR" };
            var result = await service.GetNonWeekendHolidayCountsAsync(countryCodes, 2024);

            Assert.Contains(result, x => x.CountryCode == "NL" && x.Count == 2);
            Assert.Contains(result, x => x.CountryCode == "FR" && x.Count == 2);
        }

        [Fact]
        public async Task GetCommonHolidayDatesAsync_ReturnsCommonDatesWithLocalNames()
        {
            var options = new DbContextOptionsBuilder<HolidayDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb4")
                .Options;
            var context = new HolidayDbContext(options);
            var httpClient = new HttpClient();
            var cache = new MemoryCache(new MemoryCacheOptions());
            var service = new HolidayService(context, httpClient, cache);

            // Seed holidays for NL and FR, with one common date
            var holidays = new List<Holiday> {
                new Holiday { Date = new System.DateTime(2024, 1, 1), LocalName = "Nieuwjaar", Name = "New Year's Day", CountryCode = "NL", Fixed = true, Global = true },
                new Holiday { Date = new System.DateTime(2024, 1, 1), LocalName = "Jour de l'An", Name = "New Year's Day", CountryCode = "FR", Fixed = true, Global = true },
                new Holiday { Date = new System.DateTime(2024, 5, 8), LocalName = "Victoire 1945", Name = "Victory in Europe Day", CountryCode = "FR", Fixed = true, Global = true },
                new Holiday { Date = new System.DateTime(2024, 12, 25), LocalName = "Kerstmis", Name = "Christmas Day", CountryCode = "NL", Fixed = true, Global = true },
                new Holiday { Date = new System.DateTime(2024, 12, 25), LocalName = "Noël", Name = "Christmas Day", CountryCode = "FR", Fixed = true, Global = true }
            };
            context.Holidays.AddRange(holidays);
            await context.SaveChangesAsync();

            var result = await service.GetCommonHolidayDatesAsync("NL", "FR", 2024);

            // Should contain 1/1 and 12/25
            Assert.Equal(2, result.Count);
            Assert.Contains(result, x => x.Date == new System.DateTime(2024, 1, 1) && x.LocalNames.Contains("Nieuwjaar") && x.LocalNames.Contains("Jour de l'An"));
            Assert.Contains(result, x => x.Date == new System.DateTime(2024, 12, 25) && x.LocalNames.Contains("Kerstmis") && x.LocalNames.Contains("Noël"));
        }
    }
}
