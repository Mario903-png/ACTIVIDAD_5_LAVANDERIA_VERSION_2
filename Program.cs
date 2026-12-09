using LavanderiaAppV2.Database;
using LavanderiaAppV2.Screens;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<LavanderiaDbContext>(options =>
    options.UseSqlite("Data Source=lavanderia_v2.db"));

builder.Services.AddScoped<ClienteScreen>();
builder.Services.AddScoped<OrdenScreen>();
builder.Services.AddScoped<MainScreen>();

using var host = builder.Build();

var db = host.Services.GetRequiredService<LavanderiaDbContext>();
db.Database.EnsureCreated();

var screen = host.Services.GetRequiredService<MainScreen>();
screen.Mostrar();
