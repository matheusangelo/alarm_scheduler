using System;

namespace AlarmService
{
    public class AlarmScheduler
    {
        private readonly AlarmRepository _repository;
        private readonly EmailSender _emailSender;

        public AlarmScheduler()
        {
            _repository = new AlarmRepository();
            _emailSender = new EmailSender();
        }

        public void Process()
        {
            var now = DateTime.Now;
            var alarms = _repository.GetActiveAlarms();

            foreach (var alarm in alarms)
            {
                if (ShouldRun(alarm, now))
                {
                    _emailSender.Send(
                        alarm.EmailTo,
                        "Alarme disparado",
                        $"Alarme {alarm.Id} executado em {now}"
                    );

                    _repository.UpdateLastExecution(alarm.Id);
                }
            }
        }

        private bool ShouldRun(Alarm alarm, DateTime now)
        {
            if (now.Hour != alarm.Hour)
                return false;

            if (alarm.Frequency == "WEEKLY" && now.DayOfWeek != (DayOfWeek)(alarm.DayOfWeek % 7))
                return false;

            if (alarm.Frequency == "MONTHLY" && now.Day != alarm.DayOfMonth)
                return false;

            return true;
        }
    }
}
