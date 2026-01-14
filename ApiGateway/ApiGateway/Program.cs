var builder = WebApplication.CreateBuilder(args);

// Adicionar YARP Reverse Proxy
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

// Health checks
builder.Services.AddHealthChecks();

// CORS (se necessário)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Usar CORS
app.UseCors("AllowAll");

// Health checks
app.MapHealthChecks("/health");
app.MapHealthChecks("/healthz");
app.MapHealthChecks("/readyz");

// Endpoint de informação do gateway
app.MapGet("/", () => new
{
    service = "Tech Challenge API Gateway",
    version = "1.0.0",
    timestamp = DateTime.UtcNow,
    services = new
    {
        pedidos = "http://localhost:5001",
        produtos = "http://localhost:5002",
        pagamentos = "http://localhost:5003"
    }
});

// Configurar YARP Reverse Proxy
app.MapReverseProxy();

app.Run();
