using KafkaProtobufProducer;
using KafkaProtobufProducer.Config;

// builder
var builder = Host.CreateApplicationBuilder(args);

// config options
builder.Services.AddOptions();
builder.Services.Configure<Kafka>(builder.Configuration.GetSection("Kafka"));

// hosted svc
builder.Services.AddHostedService<Worker>();

// host
var host = builder.Build();
host.Run();
