using HoopsPulse.MomentDetector;
using HoopsPulse.MomentDetector.consumers;
using HoopsPulse.MomentDetector.events;
using HoopsPulse.MomentDetector.publisher;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services.AddSingleton<MomentRuleEngine>();
builder.Services.AddHostedService<RabbitMqConsumer>();
builder.Services.AddSingleton<RabbitMqPublisher>();

var host = builder.Build();
host.Run();
