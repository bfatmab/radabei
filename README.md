# 🚲 Radabei

![CI](https://github.com/bfatmab/radabei/actions/workflows/ci.yml/badge.svg)

Find bike repair shops and spare parts in Cologne on a map.

**Live demo:** https://radabei-hva0fmf2fjbyavbp.swedencentral-01.azurewebsites.net
*(free hosting tier — the first load can take ~20 seconds while the app wakes up)*

## Features
- List and map of bike shops (Leaflet + OpenStreetMap)
- Filter by type: repair, spare parts
- REST API with full CRUD (GET, POST, PUT, DELETE) and validation
- Automated tests that run on every push

## Tech stack
- **Backend:** ASP.NET Core Web API (.NET 10), Entity Framework Core
- **Database:** PostgreSQL (Neon)
- **Frontend:** HTML, CSS, JavaScript, Leaflet
- **Testing:** xUnit, EF Core InMemory
- **CI/CD:** GitHub Actions
- **Hosting:** Azure App Service

## API
| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/businesses?city=&type=` | List businesses (optional filters) |
| GET | `/api/businesses/{id}` | Get one business |
| POST | `/api/businesses` | Create a business |
| PUT | `/api/businesses/{id}` | Update a business |
| DELETE | `/api/businesses/{id}` | Delete a business |

## Run locally
```bash
dotnet user-secrets set "ConnectionStrings:Default" "<your PostgreSQL connection string>" --project src/Radabei.Api
dotnet run --project src/Radabei.Api
dotnet test
```

## What I learned
- Keeping secrets out of source control: User Secrets in development, environment variables in production.
- Writing my first unit tests with xUnit and seeing a test fail before fixing the bug.
- Building a CI/CD pipeline so every push is tested and deployed automatically.
