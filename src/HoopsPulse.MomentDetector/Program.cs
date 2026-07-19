using HoopsPulse.MomentDetector;
using HoopsPulse.MomentDetector.consumers;
using HoopsPulse.MomentDetector.events;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services.AddSingleton<MomentRuleEngine>();
builder.Services.AddHostedService<RabbitMqConsumer>();

var host = builder.Build();
host.Run();
