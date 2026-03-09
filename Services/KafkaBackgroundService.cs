using Microsoft.Extensions.Hosting;

namespace TodoApi.Services;

public class KafkaBackgroundService : BackgroundService
{
    private readonly KafkaMessageHandler _handler;
    private readonly IConfiguration _config;
    private readonly ILogger<KafkaBackgroundService> _logger;

    public KafkaBackgroundService(KafkaMessageHandler handler, IConfiguration config, ILogger<KafkaBackgroundService> logger)
    {
        _handler = handler;
        _config = config;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var topic = _config["Kafka:Topic"] ?? "todo-topic";
        _logger.LogInformation("Starting Kafka background service for topic {Topic}", topic);
        try
        {
            await _handler.ProcessTopicAsync(topic, stoppingToken);
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kafka background service encountered an error");
        }
    }
}
