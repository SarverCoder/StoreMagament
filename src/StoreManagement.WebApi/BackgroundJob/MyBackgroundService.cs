namespace StoreManagement.WebApi.BackgroundJob;

public class MyBackgroundService : BackgroundService
{
    private readonly ILogger<MyBackgroundService> _logger;

    public MyBackgroundService(ILogger<MyBackgroundService> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {

        _logger.LogInformation("Background service ishga tushdi!");

        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Background service ishlayapti: {time}", DateTimeOffset.Now);

            // bu yerda kerakli ishlarni bajarish mumkin
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }
}