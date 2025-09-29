using Products.Application.Interfaces;
using Products.Persistence;
using Products.Persistence.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Serilog;
using FluentValidation;
using FluentValidation.AspNetCore;
using Products.Application.Profiles;
using Products.Persistence.Context;
using Products.Application.Commands;

var builder = WebApplication.CreateBuilder(args);


Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();


var conn = builder.Configuration.GetConnectionString("DefaultConnection");


builder.Services.AddDbContext<ProductsDbContext>(options =>
    options.UseSqlServer(conn));


builder.Services.AddScoped<IProductRepository, ProductRepository>();


builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssemblyContaining<CreateProductCommand>());


builder.Services.AddAutoMapper(cfg => {
    cfg.AddProfile<ProductProfile>();
});

builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductCommand>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();
app.MapControllers();

app.Run();
