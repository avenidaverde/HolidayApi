using System.Collections.Generic;

namespace HolidayApi.Models
{
    public class ImportHolidaysRequest
    {
        public List<string> Countries { get; set; } = new();
        public List<int> Years { get; set; } = new();
    }
}
