using Microsoft.EntityFrameworkCore;
using OrderService.Application.Commands;
using OrderService.Application.Interfaces;
using OrderService.Application.Profiles;
using OrderService.Persistence.Context;
using OrderService.Persistence.Repositories;
using OrderService.Application.ExternalServices;
using OrderService.Persistence.ExternalServices;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



builder.Services.AddHttpClient<ICustomerService, CustomerService>(c =>
{
    c.BaseAddress = new Uri("http://customers-api");
});

builder.Services.AddHttpClient<IProductService, ProductService>(c =>
{
    c.BaseAddress = new Uri("http://products-api"); 
});


var conn = builder.Configuration.GetConnectionString("DefaultConnection");


builder.Services.AddDbContext<OrdersDbContext>(options =>
    options.UseSqlServer(conn));


builder.Services.AddScoped<IOrderRepository, OrderRepository>();


builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateOrderCommand).Assembly));
builder.Services.AddAutoMapper(typeof(OrderProfile));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
