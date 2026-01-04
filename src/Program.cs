using System;
using System.ServiceProcess;

namespace SchedulerService
{
    static class Program
    {
        static void Main(string[] args)
        {
            if (Environment.UserInteractive)
            {
                var service = new Service1();
                service.StartService();

                Console.WriteLine("Serviço rodando em modo console...");
                Console.ReadLine();

                service.StopService();
            }
            else
            {
                ServiceBase.Run(new Service1());
            }
        }
    }
}
