using System.Text;
using Confluent.Kafka;

namespace TodoApi.Services;

public class KafkaMessageHandler
{
    private readonly ProducerConfig _producerConfig;
    private readonly ConsumerConfig _consumerConfig;
    private readonly ILogger<KafkaMessageHandler> _logger;
    private const int MaxRetries = 3;

    public KafkaMessageHandler(string bootstrapServers, ILogger<KafkaMessageHandler> logger)
    {
        _producerConfig = new ProducerConfig { BootstrapServers = bootstrapServers, EnableIdempotence = true };
        _consumerConfig = new ConsumerConfig
        {
            BootstrapServers = bootstrapServers,
            GroupId = "todoapi-group",
            EnableAutoCommit = false,
            AutoOffsetReset = AutoOffsetReset.Earliest
        };
        _logger = logger;
    }

    public async Task ProcessTopicAsync(string topic, CancellationToken ct)
    {
        using var consumer = new ConsumerBuilder<string, string>(_consumerConfig).Build();
        using var producer = new ProducerBuilder<string, string>(_producerConfig).Build();
        consumer.Subscribe(topic);

        try
        {
            while (!ct.IsCancellationRequested)
            {
                var cr = consumer.Consume(ct);
                try
                {
                    // TODO: replace with real business logic
                    _logger.LogInformation("Processing {Topic}:{Partition}/{Offset}", cr.Topic, cr.Partition, cr.Offset);

                    // Simulate processing success
                    consumer.Commit(cr);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Processing failed for message {Key}", cr.Message.Key);

                    var retryCount = GetHeaderInt(cr.Message.Headers, "RetryCount");
                    if (retryCount < MaxRetries)
                    {
                        var retryTopic = $"{topic}-retry";
                        var newHeaders = CloneHeaders(cr.Message.Headers);
                        SetHeader(newHeaders, "RetryCount", (retryCount + 1).ToString());

                        await producer.ProduceAsync(retryTopic, new Message<string, string>
                        {
                            Key = cr.Message.Key,
                            Value = cr.Message.Value,
                            Headers = newHeaders
                        }, ct);

                        _logger.LogInformation("Sent to {RetryTopic} (attempt {Attempt})", retryTopic, retryCount + 1);
                        consumer.Commit(cr);
                    }
                    else
                    {
                        var dlqTopic = $"{topic}-dlq";
                        var newHeaders = CloneHeaders(cr.Message.Headers);
                        SetHeader(newHeaders, "RetryCount", retryCount.ToString());
                        SetHeader(newHeaders, "FailureReason", ex.Message);

                        await producer.ProduceAsync(dlqTopic, new Message<string, string>
                        {
                            Key = cr.Message.Key,
                            Value = cr.Message.Value,
                            Headers = newHeaders
                        }, ct);

                        _logger.LogWarning("Moved message to DLQ {DlqTopic}", dlqTopic);
                        consumer.Commit(cr);
                    }
                }
            }
        }
        catch (OperationCanceledException) { }
        finally { consumer.Close(); }
    }

    public async Task ReprocessDlqAsync(string topic, CancellationToken ct)
    {
        var dlq = $"{topic}-dlq";
        using var dlqConsumer = new ConsumerBuilder<string, string>(_consumerConfig).Build();
        using var producer = new ProducerBuilder<string, string>(_producerConfig).Build();
        dlqConsumer.Subscribe(dlq);

        try
        {
            while (!ct.IsCancellationRequested)
            {
                var cr = dlqConsumer.Consume(ct);
                try
                {
                    var headers = CloneHeaders(cr.Message.Headers);
                    SetHeader(headers, "RetryCount", "0");

                    await producer.ProduceAsync(topic, new Message<string, string>
                    {
                        Key = cr.Message.Key,
                        Value = cr.Message.Value,
                        Headers = headers
                    }, ct);

                    dlqConsumer.Commit(cr);
                    _logger.LogInformation("Re-published DLQ message {Key} back to {Topic}", cr.Message.Key, topic);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to reprocess DLQ message {Key}", cr.Message.Key);
                    dlqConsumer.Commit(cr);
                }
            }
        }
        catch (OperationCanceledException) { }
        finally { dlqConsumer.Close(); }
    }

    // Helpers
    private static Headers CloneHeaders(Headers? h)
    {
        var headers = new Headers();
        if (h == null) return headers;
        foreach (var header in h) headers.Add(header.Key, header.GetValueBytes());
        return headers;
    }

    private static int GetHeaderInt(Headers? headers, string key)
    {
        if (headers == null) return 0;
        var h = headers.FirstOrDefault(x => x.Key == key);
        if (h == null) return 0;
        return int.TryParse(Encoding.UTF8.GetString(h.GetValueBytes()), out var v) ? v : 0;
    }

    private static void SetHeader(Headers headers, string key, string value)
    {
        try { headers.Remove(key); } catch { }
        headers.Add(key, Encoding.UTF8.GetBytes(value));
    }
}
