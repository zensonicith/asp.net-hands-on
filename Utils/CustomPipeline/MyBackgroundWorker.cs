using System.Diagnostics;

namespace MyWebApi.Utils.CustomPipeline
{
    public class MyBackgroundWorker : BackgroundService
    {
        private readonly ILogger<MyBackgroundWorker> _logger;

        public MyBackgroundWorker(ILogger<MyBackgroundWorker> logger)
        {
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("[>>> BACKGROUND PROCESSING START <<<]");

            while (!stoppingToken.IsCancellationRequested)
            {
                var stopwatch = Stopwatch.StartNew();

                _logger.LogInformation("[>>> BACKGROUND PROCESSING <<<]");
                _logger.LogInformation("Worker started at: {time}", DateTimeOffset.Now);

                try
                {
                    await DoWorkAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while executing the background task.");
                }

                stopwatch.Stop();
                _logger.LogInformation("Worker execution finished. Elapsed time: {elapsed}ms",
                    stopwatch.ElapsedMilliseconds);

                await Task.Delay(TimeSpan.FromSeconds(20), stoppingToken);
            }

            _logger.LogInformation("[>>> BACKGROUND PROCESSING STOP <<<]");

        }

        private async Task DoWorkAsync(CancellationToken ct)
        {
            _logger.LogInformation("[>>> OTHERS WORK <<<]");
            _logger.LogInformation("Doing something in background...");
            await Task.Delay(2000, ct);
        }
    }
}