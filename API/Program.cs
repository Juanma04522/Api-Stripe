using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Stripe;
using System.Transactions;

var builder = WebApplication.CreateBuilder(args);

StripeConfiguration.ApiKey = builder.Configuration["Stripe:SecretKey"];

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("DigitOnDataBase"));

builder.Services.AddScoped<ICarritoRepository, CarritoRepository>();
builder.Services.AddScoped<IInventarioRepository, InventarioRepository>();
builder.Services.AddScoped<ICarritoService, CarritoService>();
builder.Services.AddScoped<ITransactionManager, DbTransactionManager>();
builder.Services.AddScoped<IStripeService, IStripeService>();
builder.Services.AddScoped<IMetodoPagoRepository, MetodoPagoRepository>();
builder.Services.AddScoped<IPagoRepository, PagoRepository>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    // Agregamos un producto y su inventario para poder probar
    if (!context.Productos.Any())
    {
        var productoPrueba = new Producto { Id = 1, Nombre = "Laptop Gamer", Precio = 25000 };
        context.Productos.Add(productoPrueba);

        context.Inventarios.Add(new Inventario
        {
            ProductoId = 1,
            CantidadDisponible = 10,
            Producto = productoPrueba,
            RowVersion = new byte[] { 0, 0, 0, 0, 0, 0, 0, 1 }
        });

        // Agregamos un usuario de prueba si lo necesitas
        context.Usuarios.Add(new Usuario { Id = 1, Nombre = "Juan Manuel" });

        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
