using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Coffee_console
{
    public static class HostService
    {
        public static IHost CreateSettings()
        {
            IHost host = Host.CreateDefaultBuilder()
            .ConfigureServices(service =>
            {
                service.AddScoped<ConsoleGetOutData>();
                service.AddScoped<JSONGetOutData>();
                service.AddScoped<IGetData, ConsoleGetOutData>();
                service.AddScoped<IOutData, ConsoleGetOutData>();
                service.AddScoped<IGetListData, JSONGetOutData>();
                service.AddScoped<IOutData, JSONGetOutData>();
                service.AddScoped<GetDistanceService>();
            }).Build();
            return host;
        }
    }
}
