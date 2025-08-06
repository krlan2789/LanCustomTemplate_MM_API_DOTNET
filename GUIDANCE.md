# Guidance for Building Modular Monolith

## Project Structure

- **WebAPI/**: The main entry point for the application. Hosts the ASP.NET Core Web API and references modules and shared libraries.
- **Sources/**: Contains all business logic, modules, shared code, and core abstractions.
    - **Core/**: Contains domain entities, abstractions, persistence, and utilities. This is the foundation for all modules.
    - **Modules/**: Each module (e.g., CredentialModule, EventingModule, NotificationModule, UserModule) encapsulates a specific business area. Modules reference Core but should not reference each other directly.
    - **Shared/**: Contains cross-cutting concerns and utilities shared across modules.
    - **ApiGateway/**: Optional layer for API composition, routing, or aggregation.

## Guidance

1. **Separation of Concerns**

    - Place domain models, interfaces, and persistence logic in Core.
    - Implement business logic in modules. Each module should be independent and only depend on Core and Shared.

2. **Module Independence**

    - Avoid direct dependencies between modules. Use abstractions in Core or Shared for communication.
    - For cross-module communication, use events, interfaces, or shared services.

3. **Dependency Management**

    - Reference modules and shared projects in WebAPI. Do not reference WebAPI from modules.
    - Use dependency injection in WebAPI to wire up services from modules and shared code.

4. **Extensibility**

    - Add new modules by creating a new class library under Modules. Register services in WebAPI.
    - Keep module boundaries clear; do not leak implementation details between modules.

5. **Configuration**

    - Store configuration in `appsettings.json` and environment-specific files.
    - Use strongly-typed configuration classes and bind them in WebAPI.

## Adding a Class Library for New Modules (Features/Domains)

- Create a new folder under `Sources/Modules` (e.g., `Sources/Modules/OrderModule`).
- Add a new class library project (e.g., `OrderModule.csproj`) following the structure of `CredentialModule` or `UserModule`:
    - **Application/**: Contains abstractions, commands, queries, DTOs, factories.
    - **Domain/**: Contains entities, enums, domain logic.
    - **Infrastructure/**: Contains persistence, services, seeders, configurations.
- Reference `Core` and `Shared` projects in your new module's `.csproj`.
- Implement business logic in the module, using interfaces and abstractions from Core/Shared.
- Register services in your module (see `CredentialModule.cs` or `UserModule.cs` for DI patterns).
- Register the module in WebAPI by calling its registration method in the service configuration.

## Example Workflow

- Add a new business area: Create a new module in Modules, define interfaces in Core, implement logic in the module, and register services in WebAPI.
- Update shared logic: Modify Shared or Core, ensuring modules use abstractions and do not depend on implementation details.

## Best Practices

- Keep modules small and focused.
- Use interfaces and events for decoupling.
- Centralize cross-cutting concerns in Shared.
- Use Core for domain-driven design and persistence abstractions.
