using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Prueba.Aplication.Configuration;
using Prueba.Aplication.DTOs.Mappings;
using Prueba.Aplication.Interfaces.Messaging;
using Prueba.Aplication.Interfaces.Repository;
using Prueba.Aplication.Interfaces.Service;
using Prueba.Aplication.Services;
using Prueba.Aplication.Services.Messaging;
using Prueba.Data.Context;
using Prueba.Data.Repository;

var builder = WebApplication.CreateBuilder(args);

// Configuración de RabbitMQ
builder.Services.Configure<RabbitMQSettings>(
    builder.Configuration.GetSection("RabbitMQ"));
// Add services to the container.

builder.Services.AddAutoMapper(cfg => cfg.AddProfile<AutoMapperProfile>());

builder.Services.AddControllers();

builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//configurar el contexto de la base de datos
builder.Services.AddDbContext<DBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//Interface Repositorio
builder.Services.AddScoped<IProductoRepository,ProductoRepository>();
//Interface Servicio
builder.Services.AddScoped<IProductoService,ProductoServicio>();

// RabbitMQ Service (Singleton para mantener la conexión)
builder.Services.AddSingleton<IMessageQueueService, RabbitMQService>();

// Background Service para consumir mensajes de RabbitMQ
builder.Services.AddHostedService<RabbitMQConsumerHostedService>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi



builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
