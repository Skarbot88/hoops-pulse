using HoopsPulse.GameWatcher;
using HoopsPulse.GameWatcher.clients;
using HoopsPulse.GameWatcher.consumers;
using HoopsPulse.GameWatcher.events;
using HoopsPulse.GameWatcher.publishers;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

// builder.Services.AddHttpClient<IBallDontLieClient, BallDontLieClient>(client =>
// {
//     client.BaseAddress = new Uri("https://api.balldontlie.io/v1/");
//     client.DefaultRequestHeaders.Add("Authorization", builder.Configuration["BallDontLie:ApiKey"]);
// });
builder.Services.AddSingleton<IBallDontLieClient, SimulatedBallDontLieClient>();

builder.Services.AddSingleton<GameEventDetector>();
builder.Services.AddSingleton<MomentRuleEngine>();
builder.Services.AddSingleton<RabbitMqPublisher>();
builder.Services.AddHostedService<RabbitMqConsumer>();

var host = builder.Build();
host.Run();
