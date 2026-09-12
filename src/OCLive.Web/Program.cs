using OCLive.Infrastructure;
using OCLive.Web.Extensions;

var builder = WebApplication.CreateBuilder(args).AddOCLiveUserConfiguration(args);

builder.Services.AddOCLiveInfrastructure(builder.Configuration);
builder.Services.AddOCLiveWebServices();

var app = builder.Build();

app.UseOCLivePipeline();
app.MapOCLiveEndpoints();

app.Run();
