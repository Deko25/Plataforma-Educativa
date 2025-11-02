using Microsoft.EntityFrameworkCore;
using PlataformaEducativa.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

var connection = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connection, ServerVersion.AutoDetect(connection))
);

var app = builder.Build();

app.UseHttpsRedirection();

app.MapGet("/weatherforecast", () => { /* ... */ });

app.Run();