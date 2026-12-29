using UrlShortener.Api.Features.Queueing;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddQueueingLab(builder.Configuration);

var app = builder.Build();

app.MapQueueingLab();

app.Run();
