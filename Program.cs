using LaTiendaAPI.Mappings;
using LaTiendaAPI.Models;
using LaTiendaAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// 1. CONFIGURACIÓN DE CONTROLADORES (Con soporte anti-bucles para JSON)
builder.Services.AddControllers().AddJsonOptions(opt =>
{
    opt.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    opt.JsonSerializerOptions.WriteIndented = true; // Hace que el JSON en Swagger se vea ordenado
});

// Configuración de Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuración de la Base de Datos
builder.Services.AddDbContext<LatiendaContext>(opcion =>
{
    opcion.UseSqlServer(builder.Configuration.GetConnectionString("CadenaTienda"));
});



IServiceCollection serviceCollection = builder.Services.AddAutoMapper(typeof(MappingProfile));

// Inyección de dependencias para seguridad
builder.Services.AddScoped<JwtService>();

// Configuración de JWT
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Configuración del pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseSwagger();
app.UseSwaggerUI();
// 🔽 CORREGIDO: El orden de estos dos middlewares es obligatorio y vital en .NET
app.UseAuthentication(); // 1° Autenticación (¿Quién eres?)
app.UseAuthorization();  // 2° Autorización (¿Qué permisos tienes?)

app.MapControllers();
app.Run();