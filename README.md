# Instructions for candidates

This is the .NET version of the Payment Gateway challenge. If you haven't already read this [README.md](https://github.com/cko-recruitment/) on the details of this exercise, please do so now. 

## Template structure
```
src/
    PaymentGateway.Api - a skeleton ASP.NET Core Web API
test/
    PaymentGateway.Api.Tests - an empty xUnit test project
imposters/ - contains the bank simulator configuration. Don't change this

.editorconfig - don't change this. It ensures a consistent set of rules for submissions when reformatting code
docker-compose.yml - configures the bank simulator
PaymentGateway.sln
```

# Payment Gateway

## Features
- Process payments
- Retrieve payment details
- Bank simulator integration

## Tech Stack
- .NET 8 Web API
- FluentValidation
- xUnit + Moq
- Docker (Bank Simulator)

## Run Project

### 1. Start Bank Simulator
docker-compose up

### 2. Run API
dotnet run --project src/PaymentGateway.Api

### 3. Swagger
https://localhost:5001/swagger

## Assumptions
- Only USD, GBP, EUR supported
- In-memory storage
- No authentication

## Design Decisions
- Clean architecture (Application, Domain, Infrastructure)
- Separation of concerns
- No sensitive card data stored