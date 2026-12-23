# Concessionária

[![Testes](https://github.com/SaitoRenan/Vehicle-Dealership-Console-App/actions/workflows/ci.yml/badge.svg)](https://github.com/SaitoRenan/Vehicle-Dealership-Console-App/actions/workflows/ci.yml)

A web system for a used car dealership: stock, reservations, sales and financing. Built with C#, ASP.NET Core and MySQL.

It started as a console application, which is still here in [`console/`](console).

![Stock with the price on the windshield](docs/estoque.png)

| Closing a sale | Dashboard |
| --- | --- |
| ![Closing a sale](docs/venda.png) | ![Dashboard](docs/painel.png) |

![On a phone](docs/celular.png)

## What it does

- **Stock:** search by brand, model or plate, filter by status, sort by price, year or mileage. Each car is drawn in its own color with the price on the windshield.
- **Financing:** anyone can simulate installments. The server calculates them with the Price table (fixed installments).
- **Reservations:** a reserved car can only be sold to the customer who reserved it.
- **Sales:** cash or financed. The database itself refuses to sell the same car twice, even when two people click at the same time. Canceling a sale returns the car to the stock.
- **Customers:** CPF check digits, legal age and unique CPF are verified. Only signed-in users can see personal data.
- **Dashboard:** cars and money in stock, sales by month and stock by brand.

## Tech stack

| Part | Technology |
| --- | --- |
| Back end | C#, .NET 10, ASP.NET Core Web API |
| Database | MySQL, with handwritten SQL through Dapper |
| Front end | HTML, CSS and JavaScript modules, no framework |
| Tests | xUnit: the rules, plus the whole API running against a real database |
| Automation | GitHub Actions tests every push on MySQL and TiDB, and checks the Docker image |

## Project structure

```text
web/
├── Banco/         tables, sample data and database connection
├── Models/        classes that mirror the tables, and what the API receives
├── Repositories/  the SQL that reads and writes each table
├── Services/      rules: financing, reservations, sales, passwords
├── Controllers/   API addresses
└── wwwroot/       the screens
testes/            automated tests
console/           the original console version
docs/              screenshots and the study guide (Portuguese)
```

## Run locally

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download) and MySQL.

```bash
dotnet run --project web
```

Open http://localhost:5081. The first time, the page asks for your MySQL password and saves it in .NET user secrets, outside the project. Then it creates the database, the tables and the sample data. To edit, sign in with `admin` / `chave-na-mao` (this password only exists on your computer, not on a hosted site).

Run the tests:

```bash
# Windows PowerShell: $env:TESTE_BANCO="Server=localhost;User=root;Password=YOUR_PASSWORD"
export TESTE_BANCO="Server=localhost;User=root;Password=YOUR_PASSWORD"
dotnet test testes
```

## Deploy

The `Dockerfile` works on any host that runs containers, and [`render.yaml`](render.yaml) is ready for Render. Two settings are required:

| Variable | Value |
| --- | --- |
| `ConnectionStrings__Banco` | `Server=...;Port=...;User=...;Password=...;Database=concessionaria;SslMode=VerifyFull` |
| `Admin__Senha` | the administrator password |

## Guide

[docs/guia.md](docs/guia.md) explains the project in Portuguese: where to start reading, the main rules and exercises.

## License

The font Archivo is under the SIL Open Font License ([details](web/wwwroot/fontes/LICENCA.txt)).
