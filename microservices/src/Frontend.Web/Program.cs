using Frontend.Web.Components;
using Frontend.Application.Interfaces;
using Frontend.Persistence.Services;
using Blazored.Toast;

var builder = WebApplication.CreateBuilder(args);

var apiGatewayBaseUrl = builder.Configuration["ApiGateway:BaseUrl"] 
    ?? "http://localhost:5000";


var baseApiUrl = new Uri(apiGatewayBaseUrl.TrimEnd('/') + "/api/");

builder.Services.AddHttpClient<ICustomerService, CustomerService>(client =>
{
    client.BaseAddress = baseApiUrl; 
});

builder.Services.AddHttpClient<IProductService, ProductService>(client =>
{
    client.BaseAddress = baseApiUrl;
});

builder.Services.AddHttpClient<IOrderService, OrderService>(client =>
{
    client.BaseAddress = baseApiUrl;
});

builder.Services.AddBlazoredToast();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
