# EnergyApp Backend

Backend of the EnergyApp application — a REST API developed in **C# and ASP.NET Core 8**.

The application provides an API for working with electricity generation and carbon intensity data. The project was developed as a recruitment task and focuses on clean separation of responsibilities, layered architecture and integration with an external energy data API.

## Live Demo

The application is hosted on Microsoft Azure and is available online:

[Open EnergyApp](https://energy-frontend-dcauf6fbhnfrheg8.polandcentral-01.azurewebsites.net/)

## Features

* REST API built with ASP.NET Core 8
* Integration with an external carbon intensity API
* Retrieval of electricity generation data
* Calculation of charging periods based on available generation data
* Validation of requested charging duration
* Business logic separated from controllers
* Data access layer separated from business logic
* Dependency Injection
* Swagger / OpenAPI documentation
* Unit tests for business logic
* Asynchronous HTTP communication

## Architecture

The backend follows a layered architecture that separates API, business logic and data access responsibilities.

```text
EnergyApp Backend
│
├── EnergyApp/       # ASP.NET Core Web API
│   ├── Controllers/
│   ├── Extensions/
│   ├── Properties/
│   ├── Program.cs
│   └── appsettings.json
│
├── BLL/             # Business Logic Layer
│   ├── Helpers/
│   └── Services/
│
├── IBLL/            # Business Logic interfaces
│
├── DAL/             # Data Access Layer
│   ├── Http/
│   └── Repositories/
│
├── IDAL/            # Data Access interfaces
│
├── DTOs/            # Data Transfer Objects
│
└── BLL.Tests/       # Unit tests
```

The API project references the BLL, DAL, DTOs, IBLL and IDAL projects, keeping the application layers separated.

## Technology Stack

* C#
* .NET 8
* ASP.NET Core Web API
* REST
* Swagger / OpenAPI
* Dependency Injection
* HttpClient
* xUnit
* Azure App Service

The API targets **.NET 8** and uses `Microsoft.Extensions.Http` for HTTP client functionality and `Swashbuckle.AspNetCore` for Swagger/OpenAPI.

## Layer Responsibilities

### EnergyApp

The main Web API project.

It contains:

* API controllers
* application configuration
* dependency injection configuration
* API extensions
* application entry point

Controllers are responsible for handling HTTP requests and returning appropriate responses, while the actual business logic is delegated to the BLL layer.

### BLL

The Business Logic Layer contains the application's core business rules.

It is responsible for:

* processing energy data,
* calculating charging periods,
* validating requested charging durations,
* applying application-specific rules,
* coordinating data retrieved from the DAL.

The project contains dedicated `Services` and `Helpers` directories.

### DAL

The Data Access Layer is responsible for communication with external data sources.

It contains separate areas for:

* HTTP communication,
* repositories.

This keeps external API communication outside the business logic and allows the BLL to work through abstractions instead of depending directly on HTTP implementation details.

### DTOs

The DTO layer contains objects used to transfer data between the API and other application layers.

DTOs help separate API contracts from internal implementation details.

### IBLL and IDAL

`IBLL` and `IDAL` contain interfaces used to decouple the individual layers.

This allows implementations to be replaced or mocked during testing without changing the business logic.

## External API Integration

The application communicates with an external carbon intensity API to retrieve electricity generation data.

The backend processes the received data and applies application-specific rules before returning the result to the frontend.

The communication is handled asynchronously using `HttpClient`.

## Charging Period Calculation

One of the main responsibilities of the backend is determining suitable charging periods based on electricity generation data.

The application:

1. Receives the requested charging duration.
2. Retrieves the required generation data.
3. Processes available time periods.
4. Applies the business rules.
5. Determines the recommended charging period.
6. Returns the result through the REST API.

The charging start time is adjusted to the next available half-hour interval.

The application also validates that the requested charging duration is within the supported range.

## Testing

The repository contains a dedicated `BLL.Tests` project for testing the business logic.

The separation of the BLL from the API and data access layers makes it possible to test business rules independently from external HTTP communication.

## Swagger

The project uses **Swagger / OpenAPI** to document and test the API endpoints.

When running the application locally in the development environment, Swagger can be accessed through the standard ASP.NET Core Swagger endpoint.

## Getting Started

### Requirements

* .NET 8 SDK
* Visual Studio 2022 or another .NET 8 compatible IDE
* Git

### 1. Clone the repository

```bash
git clone https://github.com/maciejbros/EnergyApp_Backend.git
cd EnergyApp_Backend
```

### 2. Restore dependencies

```bash
dotnet restore
```

### 3. Build the solution

```bash
dotnet build
```

### 4. Run the API

```bash
dotnet run --project EnergyApp/EnergyApp.csproj
```

The API will start on the local address configured by ASP.NET Core.

### 5. Run tests

```bash
dotnet test
```

## Project Structure

```text
EnergyApp_Backend/
│
├── .github/
│
├── BLL/
│   ├── Helpers/
│   └── Services/
│
├── BLL.Tests/
│
├── DAL/
│   ├── Http/
│   └── Repositories/
│
├── DTOs/
│
├── IBLL/
│
├── IDAL/
│
├── EnergyApp/
│   ├── Controllers/
│   ├── Extensions/
│   ├── Properties/
│   ├── Program.cs
│   ├── appsettings.json
│   └── EnergyApp.csproj
│
└── EnergyApp.sln
```

## Development Practices

The project applies several software engineering principles:

* Separation of Concerns
* Dependency Injection
* Interface-based programming
* Layered architecture
* Single Responsibility Principle
* Asynchronous programming
* Unit testing
* REST API design

## Author

**Maciej Bros**

GitHub: https://github.com/maciejbros
