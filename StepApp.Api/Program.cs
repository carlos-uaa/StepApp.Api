using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using StepApp.Api.Configuration;
using StepApp.Api.Core.Interfaces;
using StepApp.Api.Core.Repositories;
using StepApp.Api.Core.Services;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowClientStepApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "StepApp API",
        Description = "Web API en capas para la gestión de un tablero Kanban de tareas.",
        Contact = new OpenApiContact
        {
            Name = "Carlos Gómez Dev",
            Url = new Uri("https://github.com/carlos-uaa")
        }
    });
});

// Register Services & repositories
builder.Services.AddScoped<ITasksRepository, TasksRepository>();
builder.Services.AddScoped<ITasksService, TasksService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "StepApp API v1");
        options.RoutePrefix = string.Empty;
    });
}

app.UseCors("AllowClientStepApp");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
