using Core.Common.Interface;
using Core.Common.Service;
using Core.Interfaces;

using Infra.Data.Extensions;


using System.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient("MercadoPago", client =>
{
    var token = builder.Configuration["MercadoPago:AccessToken"];
    client.BaseAddress = new Uri("https://api.mercadopago.com/");
    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", token); 
});

builder.Services.AddScoped<IMercadoPagoService, MercadoPagoService>();
builder.Services.AddSingleton<IWebhookQueue, WebhookQueue>();

builder.Services.AddHostedService<WebhookProcessorService>();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddInfraData(connectionString);
builder.Services.AddHealthChecks();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Configure the HTTP request pipeline.
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapHealthChecks("/healthz");
app.MapHealthChecks("/readyz");

app.Run();
