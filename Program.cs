// Program.cs

using DarioApi.Data;
using Microsoft.Extensions.Configuration; // Necesario para IConfiguration

var builder = WebApplication.CreateBuilder(args);

// --- Servicios ---

// 1. Inyección de Dependencias (DI): Registra el ProductoRepository (ADO.NET)
// AddScoped es una buena opción para repositorios
builder.Services.AddScoped<ProductoRepository>(); 

// 2. Configuración de CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "MiPoliticaCORS",
        policy  =>
        {
            // Permite cualquier origen, método y encabezado (AJUSTAR EN PRODUCCIÓN)
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.AddControllers();
// 3. Configuración de Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); 

var app = builder.Build();

// --- Middleware ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 4. Habilitar CORS - DEBE ir aquí
app.UseCors("MiPoliticaCORS");

app.UseAuthorization();

app.MapControllers();

app.Run();