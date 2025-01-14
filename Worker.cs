using Confluent.Kafka;
using Confluent.SchemaRegistry;
using Confluent.SchemaRegistry.Serdes;
using KafkaProtobufProducer.Config;
using KafkaProtobufProducer.Data;
using Microsoft.Extensions.Options;

namespace KafkaProtobufProducer;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly Kafka _config;

    public Worker(
        ILogger<Worker> logger,
        IOptionsMonitor<Kafka> config)
    {
        _logger = logger;   
        _config = config.CurrentValue;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var producerConfig = new ProducerConfig
        {
            BootstrapServers = _config.BootstrapServers,
            ClientId = "producer-janos",
            Partitioner = Partitioner.Murmur2Random
        };

        var schemaRegistryConfig = new SchemaRegistryConfig
        {
            Url = _config.SchemaRegistryUrl
        };

        using (var schemaRegistry = new CachedSchemaRegistryClient(schemaRegistryConfig))
        using (var producer = new ProducerBuilder<Null, Order>(producerConfig).SetValueSerializer(new ProtobufSerializer<Order>(schemaRegistry)).Build())
        {
            Order order = new Order
            {
                OrderId = 208,
                Product = "AAPL",
                Side = OrderSide.Bid,
                Size = new Money { Currency = Currencies.EUR, Value=new DecimalValue(100m)},
                Price = new Money { Currency = Currencies.EUR, Value=new DecimalValue(236.85m)},
                EntryDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTime(new DateTime(2025, 1, 10, 9, 0, 0, DateTimeKind.Utc))
            };

            var record = new Message<Null, Order>
            {
                Value = order
            };

            try
            {
                await producer.ProduceAsync(_config.TopicName, record);
                _logger.LogInformation($"Message produced to Kafka");
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error producing message");
            }
        }
    }
}