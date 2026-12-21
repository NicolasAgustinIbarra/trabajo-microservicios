# .NET microservices · Customers, orders and products

A C# solution with an ASP.NET Core gateway, three business APIs and a web frontend. Each service separates its API, application logic, domain and persistence into distinct projects.

[Solution](microservices/microservices.sln) · [Source](microservices/src) · [Development Compose file](microservices/docker-compose.dev.yml)

## Follow an order request

Start with `GET /api/orders/{id}`, where `id` is a GUID.

1. The [gateway controller](microservices/src/ApiGateway/Controllers/OrdersController.cs) matches the route and reads the order service base URL from `Services:Orders`.
2. `GetById` appends the ID and forwards the request using an `HttpClient` created by `IHttpClientFactory`. Compare that method with the [order API controller](microservices/src/OrderService.Api/Controllers/OrdersController.cs) to see where the service takes over.
3. Back in the gateway, `ToActionResult` maps the service response to the HTTP result returned to the caller.

## Source map

| Area | Entry points |
| --- | --- |
| Gateway | [Controllers](microservices/src/ApiGateway/Controllers) · [DTOs](microservices/src/ApiGateway/DTOs) |
| Customers | [API](microservices/src/Customers.Api) · [Application](microservices/src/Customers.Application) · [Domain](microservices/src/Customers.Domain) · [Persistence](microservices/src/Customers.Persistence) |
| Orders | [API](microservices/src/OrderService.Api) · [Application](microservices/src/OrderService.Application) · [Domain](microservices/src/OrderService.Domain) · [Persistence](microservices/src/OrderService.Persistence) |
| Products | [API](microservices/src/Products.Api) · [Application](microservices/src/Products.Application) · [Domain](microservices/src/Products.Domain) · [Persistence](microservices/src/Products.Persistence) |
| Web | [Frontend](microservices/src/Frontend.Web) · [Application](microservices/src/Frontend.Application) |

## Guía rápida en español

Para recorrer una consulta de pedido, abrí los dos controladores enlazados arriba. El primero recibe el identificador y dirige la solicitud al servicio configurado. El segundo expone la API de pedidos. El mapa permite comparar cómo se organizan los proyectos de clientes, pedidos y productos.
