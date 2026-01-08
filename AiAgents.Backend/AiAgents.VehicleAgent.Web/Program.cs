using AiAgents.Infrastructure;
using AiAgents.Web.BackgroundServices;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy
                .WithOrigins("http://localhost:4200")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Automotive Diagnosis Agent API",
        Version = "v1",
        Description = "Intelligent agent for automotive fault diagnosis using Sense → Think → Act → Learn cycle"
    });
});

// Register Infrastructure + Application layers
builder.Services.AddInfrastructure();
builder.Services.AddApplication();

// Register background worker
builder.Services.AddHostedService<DiagnosisAgentWorker>();

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.UseCors("AllowAngular");


app.MapControllers();

app.Logger.LogInformation("Automotive Diagnosis Agent starting...");

app.Run();