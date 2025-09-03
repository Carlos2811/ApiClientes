using System;
using System.IO;
using Microsoft.EntityFrameworkCore; // Ensure this namespace is included
using Microsoft.EntityFrameworkCore.SqlServer; // Add this namespace for UseSqlServer extension method
using Microsoft.OpenApi.Models;
using ClientesSolution.Aplication.Contracts;
using ClientesSolution.Aplication.Services;
using ClientesSolution.Infrastructure.Persistence;
using ClientesSolution.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// 1) Leer connection string (appsettings.json debe tener DefaultConnection)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found. Revisa appsettings.json");

// 2) EF Core DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString)); // Ensure Microsoft.EntityFrameworkCore.SqlServer package is installed

// 3) Inyección de dependencias (repos + servicios)
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IClienteService, ClienteService>();

// 4) Controllers y Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Clientes API", Version = "v1" });

    // Incluir XML comments si lo habilitas en el proyecto
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// Middleware básico
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Clientes API v1"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
