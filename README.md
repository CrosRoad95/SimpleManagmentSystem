I used SQLite as the database.

This project follows a simplified DDD approach where domain classes are kept together in a minimal structure. For a small project like this, splitting everything into multiple files and layers would add unnecessary complexity without real benefit.

Dependency Injection is used only where it makes sense. Most services are kept simple, and some logic (like discounts) is implemented directly without excessive registration in the DI container.

Configuration is minimal - only the connection string is used. Everything else is kept straightforward and mostly hardcoded for simplicity.

The project is structured as follows:

Program.cs – application startup and configuration (includes migrations on startup)
ApplicationDbContext.cs & Entities.cs – database context and entities
Migrations – EF Core migrations
Endpoints.cs – all API endpoints
Discounts – discount and pricing rules
Tests – integration tests with a test factory

There are integration tests included with a custom factory for running the API in a test environment.

There are no DTOs in this project to keep things simple.

The goal of this project is simplicity and clarity rather than strict enterprise architecture.