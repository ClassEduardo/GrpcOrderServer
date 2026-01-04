using GrpcOrderServer.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();
builder.Services.AddGrpcReflection();

var app = builder.Build();

app.MapGrpcService<OrderServiceImpl>();

// Reflection só em Development
if (app.Environment.IsDevelopment())
{
    app.MapGrpcReflectionService();
}

app.MapGet("/", () =>
    "Servidor gRPC ativo. Use um cliente gRPC para se comunicar.");

app.Run();
