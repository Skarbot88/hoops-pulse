using HoopsPulse.GameWatcher;
using HoopsPulse.GameWatcher.Clients;
using HoopsPulse.GameWatcher.Publishers;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

builder.Services.AddHttpClient<BallDontLieClient>(client =>
{
    client.BaseAddress = new Uri("https://api.balldontlie.io/v1/");
    client.DefaultRequestHeaders.Add("Authorization", builder.Configuration["BallDontLie:ApiKey"]);
});

builder.Services.AddSingleton<RabbitMqPublisher>();

var host = builder.Build();
host.Run();
