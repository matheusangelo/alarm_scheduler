using System;

namespace AlarmService
{
    public class Alarm
    {
        public int Id { get; set; }
        public string EmailTo { get; set; }
        public string Frequency { get; set; }
        public int Hour { get; set; }
        public int? DayOfWeek { get; set; }
        public int? DayOfMonth { get; set; }
        public DateTime? LastExecution { get; set; }
    }
}
