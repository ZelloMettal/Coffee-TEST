using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Coffee_console
{
    class Program
    {
        static void Main(string[] args)
        {
            IHost host = HostService.CreateSettings();
            GetDistanceService distanceService = host.Services.GetRequiredService<GetDistanceService>();

            distanceService.StartConsoleDistance(); 
            distanceService.StartJSONDistance();
        }
    }
}