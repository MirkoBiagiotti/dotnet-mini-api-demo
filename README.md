# .NET 8 Minimal API (Invoices/Health)

Demo **ASP.NET Core 8** minimal API con endpoint:

- `GET /health` → `{ ok: true }`
- `GET /api/invoices` → lista mock
- `POST /api/invoices` → crea invoice in memoria

## Requisiti

- .NET 8 SDK

## Avvio

```bash
dotnet restore
dotnet run --project src/DotNetMiniApiDemo
# test:
curl http://localhost:5000/health
```

## Test

```bash
dotnet test
```
