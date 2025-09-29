using Customers.Application.Commands;
using Customers.Application.Interfaces;
using Customers.Persistence;
using Customers.Persistence.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Serilog;
using FluentValidation;
using FluentValidation.AspNetCore;
using Customers.Application.Profiles;

var builder = WebApplication.CreateBuilder(args);


Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();


var conn = builder.Configuration.GetConnectionString("DefaultConnection");
          


builder.Services.AddDbContext<CustomersDbContext>(options =>
    options.UseSqlServer(conn));


builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();


builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssemblyContaining<CreateCustomerCommand>());


builder.Services.AddAutoMapper(cfg => {
    cfg.AddProfile<CustomerProfile>();
});

builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateCustomerCommand>();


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
