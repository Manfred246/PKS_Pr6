# PKS Practical Work 6

Blazor WebAssembly application hosted by ASP.NET Core for managing products in an online store.

## Projects

- `BlazorClient` - Blazor WebAssembly UI.
- `BlazorServer` - ASP.NET Core host, REST API and EF Core storage.
- `BlazorShared` - shared `Product` model with validation attributes.

## API

- `GET /api/products` - get products.
- `POST /api/products` - add product.
- `PUT /api/products` or `PUT /api/products/{id}` - update product.
- `DELETE /api/products/{id}` - delete product.

## Run

```powershell
dotnet restore
dotnet run --project BlazorServer
```

The server creates `products.db` automatically and seeds a few sample products on first start.
