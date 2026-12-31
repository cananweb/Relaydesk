# Relaydesk

A full-stack service request and workflow management application built with ASP.NET Core MVC and .NET 10.

## Features

- Account registration and sign-in with ASP.NET Core Identity
- Role foundation for Admin, Staff and Requester
- Create and manage service requests
- Request categories, priorities and status tracking
- Request comments and conversation history
- Search and filter requests
- Dashboard metrics and recent request overview
- Responsive Bootstrap interface
- SQLite persistence with Entity Framework Core

## Technology

- ASP.NET Core MVC / .NET 10
- Entity Framework Core
- ASP.NET Core Identity
- SQLite
- Bootstrap 5

## Run locally

```bash
dotnet restore
dotnet run
```

Open the local address printed by the .NET CLI. The SQLite database is initialized automatically on first startup.

## Current stage

Initial MVP foundation. Staff assignment, audit history, file attachments, pagination, reporting and automated tests are planned for upcoming iterations.

> This repository is a portfolio project. Do not use the initial MVP as a production service without additional security review, database migrations, logging and operational configuration.
