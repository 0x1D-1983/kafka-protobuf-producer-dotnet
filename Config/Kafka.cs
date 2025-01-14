namespace KafkaProtobufProducer.Config
{
    public class Kafka
    {
        public string? BootstrapServers { get; set; }
        public string? SchemaRegistryUrl { get; set; }
        public string? TopicName { get; set; }
    }
}