using AlarmService;
using System.ServiceProcess;
using System.Timers;

namespace SchedulerService
{
    public class Service1 : ServiceBase
    {
        private Timer _timer;
        private AlarmScheduler _scheduler;

        public Service1()
        {
            ServiceName = "SchedulerService";
        }

        public void StartService()
        {
            _scheduler = new AlarmScheduler();

            _timer = new Timer(60000);
            _timer.Elapsed += (s, e) => _scheduler.Process();
            _timer.Start();
        }

        public void StopService()
        {
            _timer?.Stop();
            _timer?.Dispose();
        }

        protected override void OnStart(string[] args)
        {
            StartService();
        }

        protected override void OnStop()
        {
            StopService();
        }
    }
}
