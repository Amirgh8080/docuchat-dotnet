using DocuChat.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSemanticKernel(builder.Configuration);
builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapHealthChecks("/healthz");

app.Run();

public partial class Program;
