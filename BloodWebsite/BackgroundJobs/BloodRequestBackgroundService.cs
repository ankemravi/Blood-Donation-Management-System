using BloodWebsite.Repositories.Interfaces;

namespace BloodWebsite.BackgroundJobs
{
    public class BloodRequestBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<BloodRequestBackgroundService> _logger;

        // Runs every 1 hour
        private readonly TimeSpan _interval = TimeSpan.FromHours(1);

        public BloodRequestBackgroundService(
            IServiceProvider serviceProvider,
            ILogger<BloodRequestBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("BloodRequest Background Service started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();

                    var repo = scope.ServiceProvider
                        .GetRequiredService<IBloodRequestRepository>();

                    // 1. Expire pending requests past their ExpiresAt
                    await repo.ExpireOldRequestsAsync();
                    _logger.LogInformation(
                        "[{time}] Expired old blood requests.",
                        DateTime.UtcNow);

                    // 2. Reset donor availability after 90 days
                    await repo.ResetDonorAvailabilityAsync();
                    _logger.LogInformation(
                        "[{time}] Reset donor availability.",
                        DateTime.UtcNow);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                        "Error in BloodRequest background service.");
                }

                await Task.Delay(_interval, stoppingToken);
            }
        }
    }
}