using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using FeedReaderSharp.Extensions;

namespace FeedReaderSharp.TestDataCrawler;

public static class HostBuilderHelper
{
    public static IHost BuildHost(string[] args)
    {
        ArgumentNullException.ThrowIfNull(args);

        return new HostBuilder()
            .ConfigureServices(ConfigureServices)
            .UseConsoleLifetime()
            .Build();
    }


    //
    // Private methods
    //

    private static void ConfigureServices(HostBuilderContext context, IServiceCollection services)
    {
        services.AddFeedReaderServices();

        services.AddScoped<FeedProcessor>();
    }
}
