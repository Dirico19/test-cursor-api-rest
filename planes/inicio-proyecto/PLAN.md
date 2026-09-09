---
name: .NET 9 Clean Architecture
overview: Crear desde cero una solución .NET 9 con arquitectura limpia/hexagonal (Dirico.Planner.*), iniciando el módulo de usuarios con entidades DDD, EF Core + SQL Server, repositorios, autenticación JWT, mediator/decorator propio, registro DI con Scrutor, y pruebas de endpoints vía archivos .http.
todos:
  - id: bootstrap-solution
    content: Crear solución Dirico.Planner.sln, proyectos con prefijo Dirico.Planner.*, .gitignore y referencias NuGet (incl. Scrutor)
    status: completed
  - id: domain-layer
    content: Implementar BaseEntity, User, Role, UserRole, RefreshToken e interfaces IRepository/IUnitOfWork en Dirico.Planner.Domain
    status: completed
  - id: application-mediator
    content: Implementar Mediator custom, IPipelineBehavior, ValidationBehavior, LoggingBehavior y DependencyInjection con Scrutor
    status: in_progress
  - id: application-auth
    content: Crear LoginCommand/LogoutCommand, handlers, validators, DTOs y excepciones de aplicación
    status: pending
  - id: infrastructure-persistence
    content: Implementar ApplicationDbContext, EF configurations, repositorios, UnitOfWork, auditoría y soft delete filter
    status: pending
  - id: infrastructure-security
    content: Implementar BcryptPasswordHasher, JwtTokenGenerator, configuración JWT y RefreshToken repository (DI con Scrutor)
    status: pending
  - id: webapi-layer
    content: Crear AuthController, ExceptionHandlingMiddleware, Program.cs, Swagger con JWT, appsettings y archivos .http
    status: pending
  - id: ef-migrations-seed
    content: Generar migración InitialCreate, DbInitializer con roles Admin/User y usuario admin de desarrollo
    status: pending
  - id: unit-tests
    content: Escribir tests para LoginHandler, LogoutHandler, ValidationBehavior y entidades Domain
    status: pending
  - id: http-endpoint-tests
    content: Crear archivos .http para login, logout, users/me y casos de error; documentar variables y flujo en http-client.env.json
    status: pending
isProject: false
---

# Plan: API REST .NET 9 — Clean Architecture (Módulo Usuarios)

## Contexto

El repositorio `[test-cursor-api-rest](C:\Dirico\personal_repositories\test-cursor-api-rest)` está vacío (solo README). Se construirá la solución completa desde cero.

## Convención de nombres

Todos los proyectos, namespaces y ensamblados usarán el prefijo `**Dirico.Planner.**`:


| Proyecto                               | Carpeta                                       | Namespace raíz                         |
| -------------------------------------- | --------------------------------------------- | -------------------------------------- |
| `Dirico.Planner.Domain`                | `src/Dirico.Planner.Domain/`                  | `Dirico.Planner.Domain`                |
| `Dirico.Planner.Application`           | `src/Dirico.Planner.Application/`             | `Dirico.Planner.Application`           |
| `Dirico.Planner.Infrastructure`        | `src/Dirico.Planner.Infrastructure/`          | `Dirico.Planner.Infrastructure`        |
| `Dirico.Planner.WebAPI`                | `src/Dirico.Planner.WebAPI/`                  | `Dirico.Planner.WebAPI`                |
| `Dirico.Planner.Application.UnitTests` | `tests/Dirico.Planner.Application.UnitTests/` | `Dirico.Planner.Application.UnitTests` |


Solución: `**Dirico.Planner.sln**`

## Estructura de la solución

```
test-cursor-api-rest/
├── .gitignore
├── Dirico.Planner.sln
├── src/
│   ├── Dirico.Planner.Domain/
│   ├── Dirico.Planner.Application/
│   ├── Dirico.Planner.Infrastructure/
│   └── Dirico.Planner.WebAPI/
│       └── Requests/              # Archivos .http para pruebas de endpoints
│           ├── http-client.env.json
│           ├── Auth.http
│           └── Users.http
└── tests/
    └── Dirico.Planner.Application.UnitTests/
```

**Referencias entre proyectos (hexagonal):**

```mermaid
flowchart LR
    WebAPI --> Application
    WebAPI --> Infrastructure
    Infrastructure --> Application
    Infrastructure --> Domain
    Application --> Domain
    UnitTests --> Application
    UnitTests --> Domain
```



- **Domain**: sin dependencias externas.
- **Application**: depende solo de Domain; define contratos (`IPasswordHasher`, `IJwtTokenGenerator`, etc.).
- **Infrastructure**: implementa persistencia y servicios técnicos.
- **WebAPI**: capa de entrada HTTP; compone DI y middleware.

## 1. Bootstrap y configuración base

### Comandos iniciales

```bash
dotnet new sln -n Dirico.Planner
dotnet new classlib -n Dirico.Planner.Domain -o src/Dirico.Planner.Domain -f net9.0
dotnet new classlib -n Dirico.Planner.Application -o src/Dirico.Planner.Application -f net9.0
dotnet new classlib -n Dirico.Planner.Infrastructure -o src/Dirico.Planner.Infrastructure -f net9.0
dotnet new webapi -n Dirico.Planner.WebAPI -o src/Dirico.Planner.WebAPI -f net9.0 --use-controllers
dotnet new xunit -n Dirico.Planner.Application.UnitTests -o tests/Dirico.Planner.Application.UnitTests -f net9.0
dotnet sln add src/Dirico.Planner.Domain src/Dirico.Planner.Application src/Dirico.Planner.Infrastructure src/Dirico.Planner.WebAPI tests/Dirico.Planner.Application.UnitTests
```

Referencias entre proyectos:

```bash
dotnet add src/Dirico.Planner.Application reference src/Dirico.Planner.Domain
dotnet add src/Dirico.Planner.Infrastructure reference src/Dirico.Planner.Application src/Dirico.Planner.Domain
dotnet add src/Dirico.Planner.WebAPI reference src/Dirico.Planner.Application src/Dirico.Planner.Infrastructure
dotnet add tests/Dirico.Planner.Application.UnitTests reference src/Dirico.Planner.Application src/Dirico.Planner.Domain
```

### Archivos transversales

- `[.gitignore](.gitignore)`: plantilla estándar .NET (bin/, obj/, .vs/, etc.).
- `[Directory.Build.props](Directory.Build.props)` (opcional): `TreatWarningsAsErrors`, `Nullable enable`, `ImplicitUsings enable` para consistencia.
- Eliminar archivos plantilla innecesarios (`Class1.cs`, `WeatherForecast`).

### Paquetes NuGet (todos gratuitos)


| Proyecto                                 | Paquetes                                                                                                                                                             |
| ---------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Dirico.Planner.Infrastructure**        | `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Design`, `Microsoft.AspNetCore.Authentication.JwtBearer`, `BCrypt.Net-Next`, `**Scrutor`** |
| **Dirico.Planner.Application**           | `FluentValidation`, `FluentValidation.DependencyInjectionExtensions`, `Microsoft.Extensions.Logging.Abstractions`, `**Scrutor`**                                     |
| **Dirico.Planner.WebAPI**                | `Swashbuckle.AspNetCore`, referencia a Application + Infrastructure                                                                                                  |
| **Dirico.Planner.Application.UnitTests** | `Moq`, `FluentAssertions`, `Microsoft.EntityFrameworkCore.InMemory`                                                                                                  |


> **No se usará**: MediatR, AutoMapper, ni librerías de pago. El mapeo DTO ↔ entidad será manual y explícito.

---

## 2. Inyección de dependencias con Scrutor

[Scrutor](https://github.com/khellang/Scrutor) reemplaza el escaneo manual por reflexión para registrar handlers, behaviors, repositorios y servicios de forma declarativa y mantenible.

### Application — `AddApplication()`

Ubicación: `[src/Dirico.Planner.Application/DependencyInjection.cs](src/Dirico.Planner.Application/DependencyInjection.cs)`

```csharp
public static IServiceCollection AddApplication(this IServiceCollection services)
{
    var assembly = typeof(DependencyInjection).Assembly;

    // Handlers: IRequestHandler<TRequest, TResponse>
    services.Scan(scan => scan
        .FromAssemblies(assembly)
        .AddClasses(classes => classes.AssignableTo(typeof(IRequestHandler<,>)))
        .AsImplementedInterfaces()
        .WithScopedLifetime());

    // Pipeline behaviors (decorators)
    services.Scan(scan => scan
        .FromAssemblies(assembly)
        .AddClasses(classes => classes.AssignableTo(typeof(IPipelineBehavior<,>)))
        .AsImplementedInterfaces()
        .WithTransientLifetime());

    // Mediator
    services.AddScoped<IMediator, Mediator>();

    // FluentValidation
    services.AddValidatorsFromAssembly(assembly);

    return services;
}
```

### Infrastructure — `AddInfrastructure()`

Ubicación: `[src/Dirico.Planner.Infrastructure/DependencyInjection.cs](src/Dirico.Planner.Infrastructure/DependencyInjection.cs)`

```csharp
public static IServiceCollection AddInfrastructure(
    this IServiceCollection services,
    IConfiguration configuration)
{
    services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

    var assembly = typeof(DependencyInjection).Assembly;

    // Repositorios: IUserRepository -> UserRepository, etc.
    services.Scan(scan => scan
        .FromAssemblies(assembly)
        .AddClasses(classes => classes.Where(type =>
            type.Name.EndsWith("Repository") && !type.IsAbstract))
        .AsMatchingInterface()
        .WithScopedLifetime());

    // Servicios de infraestructura: IPasswordHasher, IJwtTokenGenerator, etc.
    services.Scan(scan => scan
        .FromAssemblies(assembly)
        .AddClasses(classes => classes.Where(type =>
            type.Name.EndsWith("Hasher") ||
            type.Name.EndsWith("Generator") ||
            type.Name.EndsWith("Provider")))
        .AsMatchingInterface()
        .WithScopedLifetime());

    // UnitOfWork explícito (nombre no sigue convención de scan)
    services.AddScoped<IUnitOfWork, UnitOfWork>();

    services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(/* ... */);
    services.AddAuthorization();

    return services;
}
```

**Convenciones de Scrutor para escaneo:**


| Tipo               | Convención de nombre                          | Lifetime  |
| ------------------ | --------------------------------------------- | --------- |
| Handlers           | implementan `IRequestHandler<,>`              | Scoped    |
| Behaviors          | implementan `IPipelineBehavior<,>`            | Transient |
| Repositorios       | terminan en `Repository`                      | Scoped    |
| Servicios técnicos | terminan en `Hasher`, `Generator`, `Provider` | Scoped    |


Esto evita registros manuales uno a uno y facilita agregar nuevos handlers/repos en módulos futuros sin tocar `DependencyInjection.cs`.

---

## 3. Capa Domain — DDD base + módulo Users

Ubicación: `[src/Dirico.Planner.Domain/](src/Dirico.Planner.Domain/)`

### Entidad base auditable con soft delete

```csharp
// Dirico.Planner.Domain/Common/BaseEntity.cs
namespace Dirico.Planner.Domain.Common;

public abstract class BaseEntity
{
    public Guid Id { get; protected set; }
    public DateTime CreatedAt { get; protected set; }
    public DateTime? UpdatedAt { get; protected set; }
    public DateTime? DeletedAt { get; protected set; }
    public bool IsDeleted { get; protected set; }

    public void MarkAsDeleted() { ... }
    public void MarkAsUpdated() { ... }
}
```

- `Id`: generado en constructor/factory con `Guid.NewGuid()`.
- Métodos de dominio para marcar actualización y borrado lógico (no setters públicos en campos de auditoría).

### Entidades del módulo Users


| Entidad          | Campos específicos                                       | Relaciones                    |
| ---------------- | -------------------------------------------------------- | ----------------------------- |
| **User**         | `Username`, `PasswordHash` (nunca texto plano)           | N:M con `Role` vía `UserRole` |
| **Role**         | `Name`, `Code`                                           | N:M con `User`                |
| **UserRole**     | `UserId`, `RoleId`                                       | Entidad de unión explícita    |
| **RefreshToken** | `UserId`, `Token`, `ExpiresAt`, `RevokedAt`, `IsRevoked` | FK a `User`                   |


Reglas de dominio iniciales:

- `User.Create(username, passwordHash)` — factory method.
- `Role.Create(name, code)` — validar `Code` único conceptualmente.
- `User.AssignRole(Role role)` — agrega relación si no existe.
- `RefreshToken.Revoke()` — revoca token para logout.

### Interfaces de repositorio (puertos)

En `[src/Dirico.Planner.Domain/Repositories/](src/Dirico.Planner.Domain/Repositories/)`:

- `IUserRepository`: `GetByIdAsync`, `GetByUsernameAsync`, `AddAsync`, `UpdateAsync`, `GetWithRolesAsync`.
- `IRoleRepository`: `GetByIdAsync`, `GetByCodeAsync`, `GetAllAsync`.
- `IRefreshTokenRepository`: `AddAsync`, `GetByTokenAsync`, `RevokeAsync`.
- `IUnitOfWork`: `SaveChangesAsync`.

---

## 4. Capa Application — Casos de uso + Mediator/Decorator propio

Ubicación: `[src/Dirico.Planner.Application/](src/Dirico.Planner.Application/)`

### Mediator custom (sin MediatR)

```
Dirico.Planner.Application/
├── Abstractions/
│   └── Messaging/
│       ├── IRequest.cs
│       ├── IRequestHandler.cs
│       ├── IMediator.cs
│       ├── IPipelineBehavior.cs
│       └── Mediator.cs
```

**Contratos:**

```csharp
public interface IRequest<TResponse> { }

public interface IRequestHandler<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
}

public interface IMediator
{
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
}
```

**Implementación `Mediator`**: resuelve `IRequestHandler<TRequest,TResponse>` desde `IServiceProvider` (registrado por Scrutor) y ejecuta la cadena de behaviors.

### Decorator pattern — Pipeline Behaviors

```csharp
public interface IPipelineBehavior<TRequest, TResponse>
{
    Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken);
}
```

Behaviors iniciales:

1. `**ValidationBehavior**`: integra FluentValidation; lanza `ValidationException` si falla.
2. `**LoggingBehavior**`: log de entrada/salida con `ILogger` (request type + duración).

### Casos de uso — Auth (login/logout)


| Request                            | Handler                                                                 | Respuesta          |
| ---------------------------------- | ----------------------------------------------------------------------- | ------------------ |
| `LoginCommand(Username, Password)` | Valida credenciales, genera JWT + refresh token, persiste refresh token | `LoginResponseDto` |
| `LogoutCommand(RefreshToken)`      | Revoca refresh token en BD                                              | `Unit` / `bool`    |


### DTOs (mapeo manual)

```
Application/Users/
├── Commands/Login/
├── Commands/Logout/
└── DTOs/LoginRequestDto.cs, LoginResponseDto.cs, UserDto.cs
```

### Excepciones de aplicación

- `NotFoundException`, `UnauthorizedException`, `ValidationException` — capturadas en middleware y convertidas a ProblemDetails.

---

## 5. Capa Infrastructure — EF Core + SQL Server + Auth

Ubicación: `[src/Dirico.Planner.Infrastructure/](src/Dirico.Planner.Infrastructure/)`

### DbContext

`[ApplicationDbContext.cs](src/Dirico.Planner.Infrastructure/Persistence/ApplicationDbContext.cs)`:

- `DbSet<User>`, `DbSet<Role>`, `DbSet<UserRole>`, `DbSet<RefreshToken>`.
- Global query filter soft delete en `User` y `Role`.
- Auditoría automática en `SaveChangesAsync`.

### Configuraciones EF

- **User**: `Username` unique index, max length 100.
- **Role**: `Code` unique index.
- **UserRole**: composite key `(UserId, RoleId)`.
- **RefreshToken**: `Token` unique, FK a `User`.

### Repositorios (registrados por Scrutor)

- `UserRepository : IUserRepository`
- `RoleRepository : IRoleRepository`
- `RefreshTokenRepository : IRefreshTokenRepository`
- `UnitOfWork : IUnitOfWork` (registro explícito)

### Servicios de seguridad (registrados por Scrutor)

- `BcryptPasswordHasher : IPasswordHasher`
- `JwtTokenGenerator : IJwtTokenGenerator`

Configuración JWT en `[appsettings.json](src/Dirico.Planner.WebAPI/appsettings.json)`:

```json
"Jwt": {
  "Issuer": "Dirico.Planner",
  "Audience": "Dirico.Planner",
  "SecretKey": "<generated-dev-key>",
  "AccessTokenExpirationMinutes": 15,
  "RefreshTokenExpirationDays": 7
}
```

Connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=DiricoPlannerDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### Migraciones y seed

- Migración inicial: `InitialCreate`.
- `DbInitializer`: roles `Admin` (`ADMIN`), `User` (`USER`); usuario admin de desarrollo en `appsettings.Development.json`.

---

## 6. Capa WebAPI — Endpoints y composición

Ubicación: `[src/Dirico.Planner.WebAPI/](src/Dirico.Planner.WebAPI/)`

### Controllers


| Controller          | Endpoints                                       | Auth          |
| ------------------- | ----------------------------------------------- | ------------- |
| **AuthController**  | `POST /api/auth/login`, `POST /api/auth/logout` | Público       |
| **UsersController** | `GET /api/users/me`                             | `[Authorize]` |


### Program.cs

```csharp
builder.Services.AddApplication();       // Scrutor: handlers + behaviors
builder.Services.AddInfrastructure(builder.Configuration);  // Scrutor: repos + services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(/* JWT Bearer scheme */);
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<ExceptionHandlingMiddleware>();
```

---

## 7. Pruebas de endpoints con archivos .http

Los archivos `.http` permiten probar la API directamente desde el IDE (REST Client en VS Code / Cursor, Rider, Visual Studio 2022+) sin depender de Swagger ni herramientas externas.

Ubicación: `[src/Dirico.Planner.WebAPI/Requests/](src/Dirico.Planner.WebAPI/Requests/)`

### Variables de entorno — `http-client.env.json`

```json
{
  "development": {
    "baseUrl": "https://localhost:7xxx",
    "adminUsername": "admin",
    "adminPassword": "Admin123!"
  }
}
```

> El puerto se ajustará al generado en `launchSettings.json`. Las credenciales coincidirán con el seed de `DbInitializer`.

### `Auth.http`

```http
@baseUrl = {{baseUrl}}
@contentType = application/json

### Login — credenciales válidas
# @name login
POST {{baseUrl}}/api/auth/login
Content-Type: {{contentType}}

{
  "username": "{{adminUsername}}",
  "password": "{{adminPassword}}"
}

### Login — credenciales inválidas (esperado 401)
POST {{baseUrl}}/api/auth/login
Content-Type: {{contentType}}

{
  "username": "invalid",
  "password": "wrong"
}

### Logout — revoca refresh token
@refreshToken = {{login.response.body.refreshToken}}

POST {{baseUrl}}/api/auth/logout
Content-Type: {{contentType}}

{
  "refreshToken": "{{refreshToken}}"
}

### Logout — token ya revocado (esperado error)
POST {{baseUrl}}/api/auth/logout
Content-Type: {{contentType}}

{
  "refreshToken": "{{refreshToken}}"
}
```

### `Users.http`

```http
@baseUrl = {{baseUrl}}
@accessToken = {{login.response.body.accessToken}}

### Obtener perfil del usuario autenticado
GET {{baseUrl}}/api/users/me
Authorization: Bearer {{accessToken}}

### Perfil sin token (esperado 401)
GET {{baseUrl}}/api/users/me
```

### Flujo de prueba recomendado

```mermaid
sequenceDiagram
    participant Dev as Developer
    participant HttpFile as Auth.http
    participant API as WebAPI

    Dev->>HttpFile: Ejecutar Login válido
    HttpFile->>API: POST /api/auth/login
    API-->>HttpFile: accessToken + refreshToken
    Dev->>HttpFile: Ejecutar Users/me
    HttpFile->>API: GET /api/users/me + Bearer
    API-->>HttpFile: 200 UserDto
    Dev->>HttpFile: Ejecutar Logout
    HttpFile->>API: POST /api/auth/logout
    API-->>HttpFile: 204
    Dev->>HttpFile: Re-ejecutar Logout
    HttpFile->>API: POST /api/auth/logout
    API-->>HttpFile: 400/401 error esperado
```



**Notas:**

- `Auth.http` debe ejecutarse antes que `Users.http` para que la variable `@accessToken` quede disponible (REST Client encadena respuestas con `# @name login`).
- Incluir casos de error (401, 400) como documentación viva del contrato API.
- Agregar comentarios en cada request indicando el status code esperado.

---

## 8. Tests unitarios

Ubicación: `[tests/Dirico.Planner.Application.UnitTests/](tests/Dirico.Planner.Application.UnitTests/)`


| Test                        | Qué valida                                                        |
| --------------------------- | ----------------------------------------------------------------- |
| `LoginCommandHandlerTests`  | Credenciales válidas → token; inválidas → `UnauthorizedException` |
| `LogoutCommandHandlerTests` | Token válido → revocado; token inexistente → error                |
| `ValidationBehaviorTests`   | Request inválido → no llega al handler                            |
| `UserTests` (Domain)        | Factory, assign role, soft delete                                 |


Mocks con **Moq**; assertions con **FluentAssertions**.

---

## 9. Convenciones y buenas prácticas aplicadas

- **Prefijo de proyectos**: `Dirico.Planner.`* en solución, carpetas, `.csproj` y namespaces.
- **Idioma**: clases, métodos y propiedades en **inglés** con **PascalCase**.
- **DDD**: entidades ricas, repositorios como interfaces en Domain, lógica en Domain/Application.
- **DI con Scrutor**: escaneo por convención; sin registros manuales repetitivos.
- **Pruebas de API**: archivos `.http` como contrato ejecutable junto a Swagger.
- **Seguridad**: password hasheado, JWT + refresh token revocable.
- **Soft delete**: filtro global EF + campos `IsDeleted`/`DeletedAt`.

---

## 10. Orden de implementación sugerido

1. Bootstrap solución `Dirico.Planner.sln`, proyectos con prefijo, `.gitignore`, referencias y paquetes (incl. Scrutor).
2. Domain: `BaseEntity`, `User`, `Role`, `UserRole`, `RefreshToken`, interfaces repo.
3. Application: Mediator/Behaviors, `DependencyInjection` con Scrutor, excepciones, DTOs.
4. Application: `LoginCommand` + `LogoutCommand` con handlers y validators.
5. Infrastructure: DbContext, configurations, repos, servicios, `DependencyInjection` con Scrutor.
6. Infrastructure: migración EF + seed de roles/admin.
7. WebAPI: controllers, middleware, Program.cs, Swagger JWT.
8. WebAPI: archivos `.http` (`Auth.http`, `Users.http`, `http-client.env.json`).
9. Tests unitarios para handlers y domain.
10. Verificación: `dotnet build`, `dotnet test`, `dotnet ef database update`, probar flujo completo con archivos `.http`.

---

## 11. Verificación final

```bash
dotnet build
dotnet test
dotnet ef migrations add InitialCreate --project src/Dirico.Planner.Infrastructure --startup-project src/Dirico.Planner.WebAPI
dotnet ef database update --project src/Dirico.Planner.Infrastructure --startup-project src/Dirico.Planner.WebAPI
dotnet run --project src/Dirico.Planner.WebAPI
```

Probar con archivos `.http` (REST Client):

1. `Auth.http` → Login válido → capturar tokens.
2. `Users.http` → `GET /api/users/me` con Bearer → 200.
3. `Auth.http` → Logout → 204.
4. `Auth.http` → Logout repetido → error esperado.
5. `Auth.http` → Login inválido → 401.

Complementario: validar mismo flujo en Swagger.