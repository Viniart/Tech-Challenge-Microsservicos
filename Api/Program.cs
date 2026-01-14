using Api.Middlewere;

using Infra.Data.Extensions;

using Infrastructure;
using Infrastructure.Persistence.DbContexts;

using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

using System.Reflection;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
}); ;

//builder.Services.AddApplicationServices();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Tech Challenge - Grupo 78 API",
        Description = "API Para o Tech Challenge",
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddInfraData(connectionString);
builder.Services.AddHealthChecks();

var app = builder.Build();

if (app.Environment.IsDevelopment()) {
    using (var scope = app.Services.CreateScope()) {
        var services = scope.ServiceProvider;
        try {
            var context = services.GetRequiredService<ChallengeDbContext>();

            Thread.Sleep(TimeSpan.FromSeconds(10));

            if (context.Database.GetPendingMigrations().Any()) {
                Console.WriteLine("Aplicando migrações no banco de dados");
                context.Database.Migrate();
                Console.WriteLine("Migrações aplicadas com sucesso no banco de dados.");
            }
            else {
                Console.WriteLine("Não existem migrações pendentes.");
            }
        }
        catch (Exception ex) {
            var logger = services.GetRequiredService<ILogger<Program>>();
            logger.LogError(ex, "Ocorreu um erro ao configurar o banco de dados");
            throw;
        }
    }
}

if (app.Environment.IsDevelopment()) {
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Tech Challenge API V1");
    });
}

//app.UseHttpsRedirection();

// app.UseAuthentication();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.MapHealthChecks("/healthz");
app.MapHealthChecks("/readyz");

app.Run();