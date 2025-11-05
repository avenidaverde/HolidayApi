namespace HolidayApi.Models
{
    public class NonWeekendCountRequest
    {
        public int Year { get; set; }
        public List<string> Countries { get; set; } = new();
    }
}
