using ProyectoU3LadoCliente.Models.Entities;
using ProyectoU3LadoCliente.Repositories;
using ProyectoU3LadoCliente.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

builder.Services.AddDbContext<EstructurasDbContext>();
builder.Services.AddScoped(typeof(Repository<>));
builder.Services.AddScoped<EstructurasService>();

var app = builder.Build();

app.UseFileServer();

app.MapControllers();

app.Run();
