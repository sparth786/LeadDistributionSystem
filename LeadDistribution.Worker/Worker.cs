using LeadDistribution.Application.Options;
using LeadDistribution.Application.Services;
using Microsoft.Extensions.Options;

namespace LeadDistribution.Worker
{
	public class Worker(
		ILogger<Worker> logger,
		IServiceProvider serviceProvider,
		IOptions<LeadProcessingOptions> options) : BackgroundService
	{
		private readonly TimeSpan _interval = TimeSpan.FromSeconds(Math.Max(1, options.Value.WorkerIntervalSeconds));

		protected override async Task ExecuteAsync(CancellationToken stoppingToken)
		{
			while (!stoppingToken.IsCancellationRequested)
			{
				if (logger.IsEnabled(LogLevel.Information))
				{
					logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
				}

				try
				{
					using var scope = serviceProvider.CreateScope();
					var processor = scope.ServiceProvider.GetRequiredService<LeadProcessorService>();
					var result = await processor.ProcessLeadsAsync(stoppingToken);

					logger.LogInformation(
						"Lead processing completed at {time}. Attempted={attempted}, Success={success}, RetryScheduled={retry}, Failed={failed}",
						DateTime.UtcNow,
						result.AttemptedCount,
						result.SuccessCount,
						result.RetryScheduledCount,
						result.FailedCount);
				}
				catch (Exception ex)
				{
					logger.LogError(ex, "Error processing leads");
				}

				await Task.Delay(_interval, stoppingToken);
			}
		}
	}
}
